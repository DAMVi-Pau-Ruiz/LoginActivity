using UnityEngine;

public class LogoutManager : MonoBehaviour
{
    public void Logout()
    {
        UserSession.Instance.Logout();
        SceneManager.Instance.LoadScene("MainMenu");
    }
}
