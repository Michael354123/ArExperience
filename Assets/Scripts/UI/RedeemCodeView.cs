using UnityEngine;
using UnityEngine.UI;
using TMPro;
using ArExperience.Experiences;

namespace ArExperience.UI
{
    public class RedeemCodeView : MonoBehaviour
    {
        [SerializeField] TMP_InputField codeInput;
        [SerializeField] Button redeemButton;
        [SerializeField] Button backButton;
        [SerializeField] TMP_Text feedbackText;
        [SerializeField] GameObject loadingIndicator;
        [SerializeField] GameObject mainMenuPanel;

        void OnEnable()
        {
            redeemButton.onClick.AddListener(OnRedeemClicked);
            backButton.onClick.AddListener(GoBack);
            feedbackText.text = string.Empty;
        }

        void OnDisable()
        {
            redeemButton.onClick.RemoveListener(OnRedeemClicked);
            backButton.onClick.RemoveListener(GoBack);
        }

        async void OnRedeemClicked()
        {
            string code = codeInput.text.Trim();
            if (string.IsNullOrEmpty(code))
            {
                feedbackText.text = "Ingresa un código.";
                return;
            }

            SetLoading(true);
            feedbackText.text = string.Empty;

            string error = await ExperienceManager.Instance.RedeemCode(code);

            SetLoading(false);

            if (error == null)
            {
                feedbackText.text = "¡Experiencia desbloqueada con éxito!";
                codeInput.text = string.Empty;
            }
            else
            {
                feedbackText.text = error;
            }
        }

        void GoBack()
        {
            gameObject.SetActive(false);
            mainMenuPanel.SetActive(true);
        }

        void SetLoading(bool state)
        {
            loadingIndicator.SetActive(state);
            redeemButton.interactable = !state;
        }
    }
}
