
using DG.Tweening;
using TMPro;
using UnityEngine;

public class UpgradePopup : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField] private TMP_Text popupText;

    [Header("Animation")]
    [SerializeField] private float appearDuration = 0.25f;
    [SerializeField] private float visibleDuration = 1.2f;
    [SerializeField] private float fadeDuration = 0.4f;

    private Sequence popupSequence;

    private void Awake()
    {
        gameObject.SetActive(false);
    }

    public void Show(string message)
    {
        popupSequence?.Kill();

        gameObject.SetActive(true);

        popupText.text = message;

        canvasGroup.alpha = 1f;
        transform.localScale = Vector3.zero;

        popupSequence = DOTween.Sequence();

        popupSequence.Append(
            transform.DOScale(1f, appearDuration)
                .SetEase(Ease.OutBack)
        );

        popupSequence.AppendInterval(visibleDuration);

        popupSequence.Append(
            canvasGroup.DOFade(0f, fadeDuration)
        );

        popupSequence.OnComplete(() =>
        {
            gameObject.SetActive(false);
        });
    }

    private void OnDestroy()
    {
        popupSequence?.Kill();
    }
}
