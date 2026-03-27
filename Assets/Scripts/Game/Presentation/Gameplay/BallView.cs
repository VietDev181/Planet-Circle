using UnityEngine;

public class BallView : MonoBehaviour
{
    // ──────────────────────────────────────────────
    // Inspector
    // ──────────────────────────────────────────────
    [Header("Visual")]
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Sprite[] spritePalette;
    // Phải đúng thứ tự enum ColorType: [0]=Red [1]=Blue [2]=Green [3]=Yellow

    [Header("Bounce Settings")]
    [SerializeField] private float bounceRadius = 1.8f; // khoảng cách từ tâm đến điểm chạm (đỉnh/đáy)
    [SerializeField] private float bounceSpeed = 4f;   // tốc độ di chuyển

    // ──────────────────────────────────────────────
    // Runtime State
    // ──────────────────────────────────────────────
    private BallService ballService;
    private ColorType currentColor;
    private bool isGoingDown = true;
    private bool isActive = true;

    // ──────────────────────────────────────────────
    // Init
    // ──────────────────────────────────────────────
    public void Initialize(BallService service, ColorType startColor)
    {
        ballService = service;
        currentColor = startColor;
        ApplySprite();
    }

    // ──────────────────────────────────────────────
    // Update
    // ──────────────────────────────────────────────
    private void Update()
    {
        if (!isActive) return;

        float dir = isGoingDown ? -1f : 1f;
        transform.localPosition += Vector3.up * (dir * bounceSpeed * Time.deltaTime);

        if (isGoingDown && transform.localPosition.y <= -bounceRadius)
        {
            // ── Chạm đáy ──
            ClampY(-bounceRadius);
            isGoingDown = false;

            // 1. Kiểm tra màu (có thể trigger game over)
            ballService.HandleBounce(currentColor);

            // 2. Đổi màu bóng sang màu mới (người chơi phải xoay cho kịp)
            currentColor = ballService.GetNextColor(currentColor);
            ApplySprite();
        }
        else if (!isGoingDown && transform.localPosition.y >= bounceRadius)
        {
            // ── Chạm đỉnh → đảo chiều, đi xuống ──
            ClampY(bounceRadius);
            isGoingDown = true;
        }
    }

    // ──────────────────────────────────────────────
    // Helpers
    // ──────────────────────────────────────────────
    private void ClampY(float y)
    {
        var p = transform.localPosition;
        p.y = y;
        transform.localPosition = p;
    }

    private void ApplySprite()
    {
        if (spriteRenderer == null || spritePalette == null) return;

        int idx = (int)currentColor;
        if (idx >= 0 && idx < spritePalette.Length)
            spriteRenderer.sprite = spritePalette[idx];
    }

    /// <summary>Dừng bóng (gọi khi game over).</summary>
    public void Stop() => isActive = false;
}
