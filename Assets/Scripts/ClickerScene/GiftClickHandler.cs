
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class GiftClickHandler : MonoBehaviour
{
    [Header("Click Animation")]
    [SerializeField] private float scaleMultiplier = 0.85f;
    [SerializeField] private float animationDuration = 0.1f;

    [Header("Particles")]
    [SerializeField] private GiftParticleController particleController;

    private Button giftButton;
    private RectTransform giftRect;

    private Vector3 initialScale;
    private Tween scaleTween;

    private void Awake()
    {
        giftButton = GetComponent<Button>();
        giftRect = GetComponent<RectTransform>();

        initialScale = giftRect.localScale;

        giftButton.onClick.AddListener(HandleClick);
    }

    private void HandleClick()
    {
        scaleTween?.Kill();

        scaleTween = giftRect.DOScale(
            initialScale * scaleMultiplier,
            animationDuration
        )
        .SetEase(Ease.OutQuad)
        .OnComplete(() =>
        {
            scaleTween = giftRect.DOScale(
                initialScale,
                animationDuration
            )
            .SetEase(Ease.OutBack);
        });

        particleController.SpawnParticles(giftRect);
    }

    private void OnDestroy()
    {
        giftButton.onClick.RemoveListener(HandleClick);
        scaleTween?.Kill();
    }
}
