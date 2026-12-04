
using DG.Tweening;
using UnityEngine;

public class DOTweenSettings : MonoBehaviour
{
    private void Awake()
    {
        DOTween.SetTweensCapacity(2000, 500);
    }
}
