
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class LoginManager : MonoBehaviour
{
    [Header("Login Inputs")]
    [SerializeField] private TMP_InputField usernameInput;
    [SerializeField] private TMP_InputField passwordInput;

    [Header("Login Button")]
    [SerializeField] private Button loginButton;

    [Header("Password Toggle")]
    [SerializeField] private Toggle passwordToggle;

    [Header("FeedbackText")]
    [SerializeField] private TMP_Text feedbackText;

    [Header("Database")]
    [SerializeField] private DatabaseManager databaseManager;

    private void Start()
    {
        TogglePasswordVisibility(passwordToggle.isOn);
        loginButton.onClick.AddListener(Login);
        passwordToggle.onValueChanged.AddListener(TogglePasswordVisibility);
    }

    private void Login()
    {
        string username = usernameInput.text;
        string password = passwordInput.text;

        string feedback = "";

        if (string.IsNullOrWhiteSpace(username))
        {
            feedback = "Username cannot be empty.";
        }
        else if (string.IsNullOrEmpty(password))
        {
            feedback = "Password cannot be empty.";
        }
        else
        {
            feedback = databaseManager.LoginUser(username, password);
        }

        feedbackText.text = feedback;
    }

    private void TogglePasswordVisibility(bool isVisible)
    {
        passwordInput.contentType = isVisible? TMP_InputField.ContentType.Standard : TMP_InputField.ContentType.Password;

        passwordInput.ForceLabelUpdate();
    }
}
