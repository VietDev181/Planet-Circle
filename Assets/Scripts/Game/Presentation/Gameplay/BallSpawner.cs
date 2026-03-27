using UnityEngine;

/// <summary>
/// Quản lý quả bóng duy nhất trong game.
/// Thay thế BallSpawner cũ (không cần spawn nhiều bóng nữa —
/// 1 bóng nảy liên tục bên trong vòng tròn).
/// </summary>
public class BallManager : MonoBehaviour
{
    [Header("Ball Prefab")]
    [SerializeField] private GameObject ballPrefab; // prefab chứa BallView

    private BallService ballService;
    private BallView currentBall;
    private ColorType startColor;

    // ──────────────────────────────────────────────
    // Init
    // ──────────────────────────────────────────────
    public void Initialize(BallService ballService, ColorType startColor)
    {
        this.ballService = ballService;
        this.startColor = startColor;

        SpawnBall();
    }

    // ──────────────────────────────────────────────
    // Public API
    // ──────────────────────────────────────────────

    /// <summary>Dừng bóng khi game over.</summary>
    public void Stop()
    {
        if (currentBall != null)
            currentBall.Stop();
    }

    // ──────────────────────────────────────────────
    // Private
    // ──────────────────────────────────────────────
    private void SpawnBall()
    {
        if (ballPrefab == null)
        {
            Debug.LogError("[BallManager] ballPrefab chưa được gán!");
            return;
        }

        GameObject obj = Instantiate(ballPrefab, transform.position, Quaternion.identity);

        currentBall = obj.GetComponent<BallView>();

        if (currentBall == null)
        {
            Debug.LogError("[BallManager] Prefab không có component BallView!");
            return;
        }

        // ✅ DÙNG màu từ Circle (đã truyền từ Bootstrapper)
        currentBall.Initialize(ballService, startColor);
    }
}
