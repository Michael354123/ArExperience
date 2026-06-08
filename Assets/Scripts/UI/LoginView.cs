using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;
using ArExperience.Auth;
using ArExperience.Firebase;

namespace ArExperience.UI
{
    public class LoginView : MonoBehaviour
    {
        [Header("Inputs")]
        [SerializeField] TMP_InputField emailInput;
        [SerializeField] TMP_InputField passwordInput;

        [Header("Buttons")]
        [SerializeField] Button loginButton;
        [SerializeField] Button registerButton;
        [SerializeField] Button forgotPasswordButton;

        [Header("Feedback")]
        [SerializeField] TMP_Text feedbackText;
        [SerializeField] GameObject loadingIndicator;

        [Header("Panels")]
        [SerializeField] GameObject loginPanel;
        [SerializeField] RegisterView registerView;

        void Start()
        {
            // Subscribe once Firebase is ready
            if (FirebaseManager.Instance != null && FirebaseManager.Instance.IsInitialized)
                SubscribeToManagers();
            else if (FirebaseManager.Instance != null)
                FirebaseManager.Instance.OnFirebaseReady += SubscribeToManagers;
        }

        void SubscribeToManagers()
        {
            if (LoginManager.Instance != null)
            {
                LoginManager.Instance.OnLoginSuccess += HandleLoginSuccess;
                LoginManager.Instance.OnLoginError += HandleLoginError;
            }
        }

        void OnEnable()
        {
            loginButton.onClick.AddListener(OnLoginClicked);
            registerButton.onClick.AddListener(ShowRegister);
            forgotPasswordButton.onClick.AddListener(OnForgotPassword);
        }

        void OnDisable()
        {
            loginButton.onClick.RemoveListener(OnLoginClicked);
            registerButton.onClick.RemoveListener(ShowRegister);
            forgotPasswordButton.onClick.RemoveListener(OnForgotPassword);
            if (LoginManager.Instance != null)
            {
                LoginManager.Instance.OnLoginSuccess -= HandleLoginSuccess;
                LoginManager.Instance.OnLoginError -= HandleLoginError;
            }
            if (FirebaseManager.Instance != null)
                FirebaseManager.Instance.OnFirebaseReady -= SubscribeToManagers;
        }

        async void OnLoginClicked()
        {
            if (LoginManager.Instance == null)
            {
                feedbackText.text = "Inicializando Firebase, espera un momento...";
                return;
            }
            SetLoading(true);
            feedbackText.text = string.Empty;
            await LoginManager.Instance.Login(emailInput.text, passwordInput.text);
        }

        async void OnForgotPassword()
        {
            if (LoginManager.Instance == null) return;
            SetLoading(true);
            feedbackText.text = "Enviando correo de recuperacion...";
            await LoginManager.Instance.SendPasswordReset(emailInput.text);
            feedbackText.text = "Correo enviado. Revisa tu bandeja.";
            SetLoading(false);
        }

        void HandleLoginSuccess()
        {
            SetLoading(false);
            feedbackText.text = string.Empty;
            SceneManager.LoadScene("MainMenuScene");
        }

        void HandleLoginError(string error)
        {
            SetLoading(false);
            feedbackText.text = error;
        }

        void ShowRegister()
        {
            loginPanel.SetActive(false);
            if (registerView != null) registerView.gameObject.SetActive(true);
        }

        void SetLoading(bool state)
        {
            if (loadingIndicator != null) loadingIndicator.SetActive(state);
            loginButton.interactable = !state;
        }
    }
}
