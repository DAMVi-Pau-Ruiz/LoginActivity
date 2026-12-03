
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ClearInputs : MonoBehaviour
{
    [SerializeField] private TMP_InputField[] inputs;
    [SerializeField] private Toggle[] toggles;
    [SerializeField] private TMP_Text feedbackText;

    private void OnDisable()
    {
        Debug.Log("ClearInputs desactivado");

        foreach (TMP_InputField input in inputs)
        {
            input.text = "";
        }

        foreach(Toggle toggle in toggles)
        {
            toggle.isOn = false;
        }

        feedbackText.text = string.Empty;
    }
}
