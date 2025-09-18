using DG.Tweening;
using UnityEngine;

public class CarVisuales : MonoBehaviour
{
    [SerializeField] float bounceHeight = 0.02f; // tiny vertical shake
    [SerializeField] float bounceTime = 0.3f;
    [SerializeField] float tiltAngle = 0.5f; // slight side tilt
    [SerializeField] float tiltTime = 0.4f;

    private Tween bounceTween;
    private Tween tiltTween;
    private void Start()
    {
        bounceHeight *= Random.Range(0.8f, 1.2f);
        tiltAngle *= Random.Range(0.8f, 1.5f);

        bounceTween  = transform.DOLocalMoveY(bounceHeight, bounceTime)
        .SetLoops(-1, LoopType.Yoyo)
        .SetEase(Ease.InOutSine);

        // Tiny left-right tilt
        tiltTween =  transform.DOLocalRotate(new Vector3(0, 0, tiltAngle), tiltTime, RotateMode.LocalAxisAdd)
            .SetLoops(-1, LoopType.Yoyo)
            .SetEase(Ease.InOutSine);
    }

    private void OnDestroy()
    {
      
        bounceTween?.Kill();
        tiltTween?.Kill();
    }
}
