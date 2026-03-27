using UnityEngine;
using DG.Tweening;

public class CircleController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform circleTransform;

    [Header("4 Cung — arc[0] phải đặt ở đáy vòng tròn trong Scene")]
    [SerializeField] private ArcView[] arcs; // độ dài đúng 4

    [Header("Settings")]
    [SerializeField] private float duration = 0.25f;
    [SerializeField] private Ease ease = Ease.OutBack;

    private CircleRotationService rotationService;

    public void Initialize(CircleRotationService service)
    {
        rotationService = service;
    }


    public ColorType GetBottomArcColor()
    {
        return arcs[rotationService.BottomArcIndex].Color;
    }

    private void Update()
    {
        if (!rotationService.CanRotate) return;

        if (Input.GetMouseButtonDown(0))
            HandleTap(Input.mousePosition);

        if (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began)
            HandleTap(Input.GetTouch(0).position);
    }

    private void HandleTap(Vector2 screenPos)
    {
        RotateDirection dir = screenPos.x < Screen.width / 2f
            ? RotateDirection.Left
            : RotateDirection.Right;

        Rotate(dir);
    }

    private void Rotate(RotateDirection dir)
    {
        float targetAngle = rotationService.GetTargetAngle(dir);

        rotationService.SetRotating(true);

        circleTransform
            .DORotate(new Vector3(0, 0, targetAngle), duration, RotateMode.FastBeyond360)
            .SetEase(ease)
            .OnComplete(() => rotationService.SetRotating(false));
    }
}
