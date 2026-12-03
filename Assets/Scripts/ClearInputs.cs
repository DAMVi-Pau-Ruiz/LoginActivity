
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ClearInputs : MonoBehaviour
{
    [SerializeField] private TMP_InputField[] inputs;
    [SerializeField] private Toggle[] toggles;
    [SerializeField] private TMP_Text[] texts;

    private void OnDisable()
    {
        foreach (TMP_InputField input in inputs)
        {
            input.text = "";
        }

        foreach(Toggle toggle in toggles)
        {
            toggle.isOn = false;
        }

        foreach (TMP_Text text in texts)
        {
            text.text = "";
        }
    }
}
