using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Bootstrap toàn bộ game theo Clean Architecture.
/// Thay đổi so với phiên bản cũ:
///   • HexController     → CircleController
///   • HexRotationService→ CircleRotationService  (bước 90° thay vì 60°)
///   • BallSpawner       → BallManager            (1 bóng nảy liên tục)
///   • BallService nhận thêm delegate getBottomArcColor
/// </summary>
public class GameBootstrapper : MonoBehaviour
{
    [Header("Infrastructure")]
    [SerializeField] private AudioService audioServiceMono;

    [Header("Presentation — Gameplay")]
    [SerializeField] private CircleController circleController;
    [SerializeField] private BallManager ballManager;

    [Header("Presentation — UI")]
    [SerializeField] private GameController gameController;
    [SerializeField] private UIGame uiGame;
    [SerializeField] private UISetting uiSetting;

    private void Awake()
    {
        // ── Infrastructure ────────────────────────────
        IAudioService audio = audioServiceMono;
        SaveSystem saveSystem = new SaveSystem();
        ScoreModel scoreModel = new ScoreModel(saveSystem.LoadHighScore());
        ScoreUseCase scoreUseCase = new ScoreUseCase(scoreModel);

        // ── Core services ─────────────────────────────
        GameService gameService = new GameService(scoreUseCase);
        CircleRotationService rotationService = new CircleRotationService();
        DifficultyService difficultyService = new DifficultyService(); // giữ nếu muốn tăng tốc bóng theo điểm

        // Khởi tạo CircleController trước để dùng làm delegate
        circleController.Initialize(rotationService);

        // BallService nhận delegate → lấy màu cung đáy tại thời điểm bóng chạm
        BallService ballService = new BallService(
            gameService,
            () => circleController.GetBottomArcColor()
        );

        // ── State Machine ─────────────────────────────
        var states = new Dictionary<GameStateType, IGameState>
        {
            { GameStateType.Playing,  new PlayingState(gameService)  },
            { GameStateType.GameOver, new GameOverState()            }
        };

        GameStateMachine stateMachine = new GameStateMachine(states);
        gameService.SetStateMachine(stateMachine);

        // Dừng bóng khi game over
        gameService.OnGameOver += (_, __) => ballManager.Stop();

        // ── Inject ────────────────────────────────────
        gameController.Initialize(gameService, saveSystem, audio);
        ColorType startColor = circleController.GetBottomArcColor();
        ballManager.Initialize(ballService, startColor);
        uiGame.Initialize(audio);
        uiSetting.Initialize(audio);

        // ── Start ─────────────────────────────────────
        stateMachine.ChangeState(GameStateType.Playing);
    }
}
