using UnityEngine;
using UnityEngine.UI;

public class ToggleManager : MonoBehaviour
{
    [SerializeField] private Toggle toggle;
    [SerializeField] private Image background;

    private void Start()
    {
        toggle.onValueChanged.AddListener(ChangeBackgroundAlpha);
        ChangeBackgroundAlpha(toggle.isOn);
    }

    private void ChangeBackgroundAlpha(bool isOn)
    {
        Color color = background.color;
        color.a = isOn ? 0 : 1;
        background.color = color;
    }
}
