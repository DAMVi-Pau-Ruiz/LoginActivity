using UnityEngine;

public class UserSession : MonoBehaviour
{
    public static UserSession Instance {  get; private set; }

    public int UserID { get; private set; }

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void SetUserID(int userID)
    {
        this.UserID = userID;
    }

    public void Logout()
    {
        UserID = -1;
    }
}
