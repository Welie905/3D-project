using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

[DisallowMultipleComponent]
public sealed class CardSlotTween : MonoBehaviour
{
    [Header("入場設定")]
    [SerializeField, Min(0f)] private float startDelay;
    [SerializeField, Min(0f)] private float cardInterval = 0.12f;
    [SerializeField, Min(0.01f)] private float duration = 0.35f;
    [SerializeField, Min(0f)] private float startScale = 0.7f;
    [SerializeField, Min(0f)] private float endScale = 1f;
    [SerializeField, Range(0f, 1f)] private float startAlpha;
    [SerializeField, Range(0f, 1f)] private float endAlpha = 1f;
    [SerializeField] private Vector2 startOffset = new(0f, -60f);
    [SerializeField] private Ease scaleEase = Ease.OutBack;
    [SerializeField] private Ease moveEase = Ease.OutCubic;
    [SerializeField] private Ease fadeEase = Ease.OutQuad;
    [SerializeField] private bool useCustomCurve;
    [SerializeField] private AnimationCurve customCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

    private sealed class Slot
    {
        public CanvasGroup Group;
        public RectTransform Rect;
        public Vector2 Position;
        public Vector3 Scale;
        public float Alpha;
        public bool Interactable;
        public bool BlocksRaycasts;
    }

    private readonly List<Slot> slots = new();
    private Sequence sequence;

    public void Play(UpgradeRewardCard[] cards)
    {
        Stop();
        if (!isActiveAndEnabled || cards == null)
            return;

        Canvas.ForceUpdateCanvases();
        sequence = DOTween.Sequence().SetUpdate(true).Pause();

        foreach (UpgradeRewardCard card in cards)
        {
            if (card == null || !card.gameObject.activeInHierarchy ||
                card.transform is not RectTransform rect)
                continue;

            if (!card.TryGetComponent(out CanvasGroup group))
                group = card.gameObject.AddComponent<CanvasGroup>();

            var slot = new Slot
            {
                Group = group,
                Rect = rect,
                Position = rect.anchoredPosition,
                Scale = rect.localScale,
                Alpha = group.alpha,
                Interactable = group.interactable,
                BlocksRaycasts = group.blocksRaycasts
            };

            float time = startDelay + slots.Count * cardInterval;
            slots.Add(slot);
            group.interactable = false;
            group.blocksRaycasts = false;
            group.alpha = startAlpha;
            rect.localScale = slot.Scale * startScale;
            rect.anchoredPosition = slot.Position + startOffset;

            Tween scale = rect.DOScale(slot.Scale * endScale, duration).SetEase(scaleEase);
            if (useCustomCurve && customCurve != null && customCurve.length >= 2)
                scale.SetEase(customCurve);

            sequence.Insert(time, scale);
            sequence.Insert(time, rect.DOAnchorPos(slot.Position, duration).SetEase(moveEase));
            sequence.Insert(time, group.DOFade(endAlpha, duration).SetEase(fadeEase));
        }

        if (slots.Count == 0)
        {
            Debug.LogWarning("沒有可播放動畫的獎勵卡片。", this);
            Stop();
            return;
        }

        sequence.OnComplete(() =>
        {
            sequence = null;
            RestoreInteraction();
        }).Play();
    }

    private void RestoreInteraction()
    {
        foreach (Slot slot in slots)
        {
            if (slot.Group == null)
                continue;

            slot.Group.interactable = slot.Interactable;
            slot.Group.blocksRaycasts = slot.BlocksRaycasts;
        }
    }

    public void Stop()
    {
        sequence?.Kill();
        sequence = null;
        RestoreInteraction();

        foreach (Slot slot in slots)
        {
            if (slot.Rect != null)
            {
                slot.Rect.anchoredPosition = slot.Position;
                slot.Rect.localScale = slot.Scale;
            }

            if (slot.Group != null)
                slot.Group.alpha = slot.Alpha;
        }

        slots.Clear();
    }

    private void OnDisable()
    {
        Stop();
    }
}
