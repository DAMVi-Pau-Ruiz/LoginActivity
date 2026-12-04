using UnityEngine;

public class LogoutManager : MonoBehaviour
{
    [SerializeField] private ClickerManager clickerManager;

    public void Logout()
    {
        clickerManager.SaveScore();
        UserSession.Instance.Logout();
        SceneManager.Instance.LoadScene("MainMenu");
    }
}
