using DG.Tweening;
using UnityEngine;

[DisallowMultipleComponent]
public sealed class ScaleTween : MonoBehaviour
{
    [Header("縮放設定")]
    [SerializeField] private Vector3 startScale = Vector3.one * 1.5f;
    [SerializeField] private Vector3 endScale = Vector3.one;
    [SerializeField, Min(0f)] private float duration = 0.3f;
    [SerializeField] private Ease ease = Ease.OutQuad;
    [SerializeField] private AnimationCurve customCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);
    [SerializeField] private bool useCustomCurve;

    [Header("播放設定")]
    [SerializeField] private bool playOnEnable = true;
    [SerializeField] private bool ignoreTimeScale;

    private Tween scaleTween;

    private void OnEnable()
    {
        if (playOnEnable)
        {
            Play();
        }
    }

    public void Play()
    {
        Stop();
        transform.localScale = startScale;

        if (duration <= 0f)
        {
            transform.localScale = endScale;
            return;
        }

        scaleTween = transform.DOScale(endScale, duration)
            .SetEase(useCustomCurve && customCurve != null && customCurve.length >= 2
                ? Ease.Linear
                : ease)
            .SetUpdate(ignoreTimeScale)
            .SetAutoKill(true)
            .OnKill(() => scaleTween = null);

        if (useCustomCurve && customCurve != null && customCurve.length >= 2)
        {
            scaleTween.SetEase(customCurve);
        }
    }

    public void Stop()
    {
        scaleTween?.Kill();
        scaleTween = null;
    }

    private void OnDisable()
    {
        Stop();
    }

    private void OnDestroy()
    {
        Stop();
    }

    private void OnValidate()
    {
        duration = Mathf.Max(0f, duration);
    }
}
