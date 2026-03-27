public class CircleRotationService
{
    // ──────────────────────────────────────────────
    // Properties
    // ──────────────────────────────────────────────
    public float CurrentAngle { get; private set; }

    /// <summary>
    /// Index trong mảng arcs[] của CircleController đang nằm ở vị trí đáy.
    /// arcs[0] phải được đặt ở dưới cùng trong Unity khi angle = 0.
    /// </summary>
    public int BottomArcIndex { get; private set; } = 0;

    public bool CanRotate => !isRotating;

    // ──────────────────────────────────────────────
    // Privates
    // ──────────────────────────────────────────────
    private const float STEP = 90f;
    private const int ARC_COUNT = 4;
    private bool isRotating;

    // ──────────────────────────────────────────────
    // Public API
    // ──────────────────────────────────────────────
    public float GetTargetAngle(RotateDirection direction)
    {
        float delta = direction == RotateDirection.Left ? STEP : -STEP;
        CurrentAngle += delta;

        // Cập nhật cung đáy theo chiều xoay
        if (direction == RotateDirection.Left)
            BottomArcIndex = (BottomArcIndex + 1) % ARC_COUNT;
        else
            BottomArcIndex = (BottomArcIndex - 1 + ARC_COUNT) % ARC_COUNT;

        return CurrentAngle;
    }

    public void SetRotating(bool value) => isRotating = value;

    public void Reset()
    {
        CurrentAngle = 0f;
        BottomArcIndex = 0;
        isRotating = false;
    }
}
