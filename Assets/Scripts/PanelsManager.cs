using UnityEngine;

public class PanelsManager : MonoBehaviour
{
    [SerializeField] GameObject LoginPanel;
    [SerializeField] GameObject RegisterPanel;

    private void Start()
    {
        HidePanels();
        ShowLogin();
    }

    public void ShowLogin()
    {
        HidePanels();
        LoginPanel.SetActive(true);
    }

    public void ShowRegister()
    {
        HidePanels();
        RegisterPanel.SetActive(true);
    }

    private void HidePanels()
    {
        LoginPanel.SetActive(false);
        RegisterPanel.SetActive(false);
    }
}
