using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class RegisterManager : MonoBehaviour
{
    [Header("Login Inputs")]
    [SerializeField] private TMP_InputField usernameInput;
    [SerializeField] private TMP_InputField passwordInput;
    [SerializeField] private TMP_InputField password2Input;

    [Header("Login Button")]
    [SerializeField] private Button registerButton;

    [Header("Password Toggle")]
    [SerializeField] private Toggle passwordToggle;
    [SerializeField] private Toggle password2Toggle;

    [Header("FeedbackText")]
    [SerializeField] private TMP_Text feedbackText;

    [Header("Script References")]
    [SerializeField] private DatabaseManager databaseManager;
    [SerializeField] private PanelsManager panelsManager;

    private void Start()
    {
        TogglePasswordVisibility(passwordToggle.isOn);
        TogglePassword2Visibility(password2Toggle.isOn);
        registerButton.onClick.AddListener(Register);
        passwordToggle.onValueChanged.AddListener(TogglePasswordVisibility);
        password2Toggle.onValueChanged.AddListener(TogglePassword2Visibility);
        feedbackText.text = "";
    }

    private void Register()
    {
        string username = usernameInput.text;
        string password = passwordInput.text;
        string password2 = password2Input.text;
        string feedback = "";

        if (string.IsNullOrWhiteSpace(username))
        {
            feedback = "Username cannot be empty.";
        }
        else if (string.IsNullOrEmpty(password) || string.IsNullOrEmpty(password2))
        {
            feedback = "Password cannot be empty.";
        }
        else if (!password.Equals(password2))
        {
            feedback = "Passwords don't match.";
        }
        else if (!IsValidPassword(password))
        {
            feedback = "Password can only contain letters and numbers.";
        }
        else
        {
            bool success = databaseManager.RegisterUser(username, password, out feedback);

            if (success)
            {
                feedback = "";
                panelsManager.ShowLogin();
            }
        }

        feedbackText.text = feedback;
        Debug.Log("RegisterManager escribe: " + feedbackText.text);
    }

    private void TogglePasswordVisibility(bool isVisible)
    {
        passwordInput.contentType = isVisible ? TMP_InputField.ContentType.Standard : TMP_InputField.ContentType.Password;

        passwordInput.ForceLabelUpdate();
    }

    private void TogglePassword2Visibility(bool isVisible)
    {
        password2Input.contentType = isVisible ? TMP_InputField.ContentType.Standard : TMP_InputField.ContentType.Password;

        password2Input.ForceLabelUpdate();
    }

    private bool IsValidPassword(string password)
    {
        foreach (char character in password)
        {
            if (!((character >= 'A' && character <= 'Z') ||
                  (character >= 'a' && character <= 'z') ||
                  (character >= '0' && character <= '9')))
            {
                return false;
            }
        }

        return true;
    }
}
