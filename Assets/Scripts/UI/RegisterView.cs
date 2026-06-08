using UnityEngine;
using UnityEngine.UI;
using TMPro;
using ArExperience.Auth;

namespace ArExperience.UI
{
    public class RegisterView : MonoBehaviour
    {
        [Header("Inputs")]
        [SerializeField] TMP_InputField emailInput;
        [SerializeField] TMP_InputField passwordInput;
        [SerializeField] TMP_InputField confirmPasswordInput;

        [Header("Buttons")]
        [SerializeField] Button registerButton;
        [SerializeField] Button backButton;

        [Header("Feedback")]
        [SerializeField] TMP_Text feedbackText;
        [SerializeField] GameObject loadingIndicator;

        [SerializeField] GameObject loginPanel;

        void OnEnable()
        {
            registerButton.onClick.AddListener(OnRegisterClicked);
            backButton.onClick.AddListener(GoBack);
            RegisterManager.Instance.OnRegisterSuccess += HandleSuccess;
            RegisterManager.Instance.OnRegisterError += HandleError;
        }

        void OnDisable()
        {
            registerButton.onClick.RemoveListener(OnRegisterClicked);
            backButton.onClick.RemoveListener(GoBack);
            if (RegisterManager.Instance != null)
            {
                RegisterManager.Instance.OnRegisterSuccess -= HandleSuccess;
                RegisterManager.Instance.OnRegisterError -= HandleError;
            }
        }

        async void OnRegisterClicked()
        {
            SetLoading(true);
            await RegisterManager.Instance.Register(emailInput.text, passwordInput.text, confirmPasswordInput.text);
        }

        void HandleSuccess()
        {
            SetLoading(false);
            feedbackText.text = "¡Registro exitoso! Iniciando sesión...";
        }

        void HandleError(string error)
        {
            SetLoading(false);
            feedbackText.text = error;
        }

        void GoBack()
        {
            gameObject.SetActive(false);
            loginPanel.SetActive(true);
        }

        void SetLoading(bool state)
        {
            loadingIndicator.SetActive(state);
            registerButton.interactable = !state;
        }
    }
}
