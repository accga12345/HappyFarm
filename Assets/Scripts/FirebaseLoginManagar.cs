using UnityEngine;
using UnityEngine.UI;
using Firebase.Auth;
using Firebase.Extensions;
using UnityEngine.SceneManagement;

public class FirebaseLoginManagar : MonoBehaviour
{
    [Header("Register")]
    [SerializeField] InputField emailInputField;
    [SerializeField] InputField passwordInputField;
    [SerializeField] InputField confirmPasswordInputField;
    [SerializeField] Button registerButton;

    [Header("Login")]
    [SerializeField] InputField loginEmailInputField;
    [SerializeField] InputField loginPasswordInputField;
    [SerializeField] Button loginButton;

    [Header("Switch Form button")]
    [SerializeField] Button switchFromLoginToRegister;
    [SerializeField] Button switchFromRegisterToLogin;

    [Header("Game Object")]
    [SerializeField] GameObject registerForm;
    [SerializeField] GameObject loginForm;

    private FirebaseAuth firebaseAuth;

    private void Start()
    {
        firebaseAuth = FirebaseAuth.DefaultInstance;
        registerButton.onClick.AddListener(RegisterUser);
        loginButton.onClick.AddListener(LoginUser);
        switchFromLoginToRegister.onClick.AddListener(SwitchFrom);
        switchFromRegisterToLogin.onClick.AddListener(SwitchFrom);
    }

    public void RegisterUser()
    {
        string email = emailInputField.text;
        string password = passwordInputField.text;
        string confirmPassword = confirmPasswordInputField.text;

        if (password != confirmPassword)
        {
            Debug.LogError("Passwords do not match.");
            return;
        }

        if (password.Length < 6)
        {
            Debug.LogError("Password must be at least 6 characters long.");
            return;
        }

        firebaseAuth.CreateUserWithEmailAndPasswordAsync(email, password).ContinueWithOnMainThread(task =>
        {
            if (task.IsCanceled)
            {
                Debug.LogError("Registration canceled.");
                return;
            }
            if (task.IsFaulted)
            {
                Debug.LogError("Registration failed: " + task.Exception);
                return;
            }

            FirebaseUser newUser = task.Result.User;
            Debug.Log("Registration successful: " + newUser.Email);
        });
    }

    public void LoginUser()
    {
        string email = loginEmailInputField.text;
        string password = loginPasswordInputField.text;

        firebaseAuth.SignInWithEmailAndPasswordAsync(email, password).ContinueWithOnMainThread(task =>
        {
            if (task.IsCanceled)
            {
                Debug.LogError("Login canceled.");
                return;
            }
            if (task.IsFaulted)
            {
                Debug.LogError("Login failed: " + task.Exception);
                return;
            }
            FirebaseUser user = task.Result.User;
            Debug.Log("Login successful: " + user.Email);

            // Load the game scene
            SceneManager.LoadScene(1);
        });
    }

    public void SwitchFrom()
    {
        loginForm.SetActive(!loginForm.activeSelf);
        registerForm.SetActive(!registerForm.activeSelf);


    }
    

}
