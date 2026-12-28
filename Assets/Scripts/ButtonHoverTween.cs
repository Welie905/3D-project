using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[DisallowMultipleComponent]
[RequireComponent(typeof(Button))]
public sealed class ButtonHoverTween : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [Header("縮放目標")]
    [SerializeField] private RectTransform scaleTarget;

    [Header("呼吸設定")]
    [SerializeField, Min(0f)] private float minScale = 1.02f;
    [SerializeField, Min(0f)] private float maxScale = 1.08f;
    [SerializeField, Min(0.01f)] private float breathDuration = 0.6f;
    [SerializeField] private Ease breathEase = Ease.InOutSine;

    [Header("進出設定")]
    [SerializeField, Min(0.01f)] private float enterDuration = 0.15f;
    [SerializeField, Min(0.01f)] private float exitDuration = 0.15f;
    [SerializeField] private Ease transitionEase = Ease.OutQuad;
    [SerializeField] private bool ignoreTimeScale = true;

    private Button button;
    private Tween tween;
    private Vector3 originalScale;
    private bool hovering;
    private bool captured;
    private bool returning;

    private void Awake()
    {
        button = GetComponent<Button>();

        if (scaleTarget == null)
            scaleTarget = transform as RectTransform;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        hovering = true;
        TryPlay();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        hovering = false;
        Restore(true);
    }

    private void Update()
    {
        if (hovering && button.IsInteractable())
        {
            if (!captured || returning)
                TryPlay();
        }
        else if (captured && !button.IsInteractable())
        {
            Restore(false);
        }
    }

    private void TryPlay()
    {
        if (!isActiveAndEnabled || !button.IsInteractable() || scaleTarget == null || (captured && !returning))
            return;

        tween?.Kill();
        if (!captured)
            originalScale = scaleTarget.localScale;
        captured = true;
        returning = false;

        tween = scaleTarget.DOScale(originalScale * minScale, enterDuration)
            .SetEase(transitionEase)
            .SetUpdate(ignoreTimeScale)
            .OnComplete(() =>
            {
                tween = scaleTarget.DOScale(originalScale * maxScale, breathDuration)
                    .SetEase(breathEase)
                    .SetLoops(-1, LoopType.Yoyo)
                    .SetUpdate(ignoreTimeScale);
            });
    }

    private void Restore(bool animate)
    {
        if (!captured)
            return;

        tween?.Kill();
        tween = null;

        if (scaleTarget == null)
        {
            captured = false;
            return;
        }

        returning = animate;
        if (animate)
        {
            tween = scaleTarget.DOScale(originalScale, exitDuration)
                .SetEase(transitionEase)
                .SetUpdate(ignoreTimeScale)
                .OnComplete(() =>
                {
                    captured = false;
                    returning = false;
                    tween = null;
                });
        }
        else
        {
            scaleTarget.localScale = originalScale;
            captured = false;
        }
    }

    private void OnDisable()
    {
        hovering = false;
        Restore(false);
    }

    private void OnValidate()
    {
        maxScale = Mathf.Max(minScale, maxScale);
    }
}
