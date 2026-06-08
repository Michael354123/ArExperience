using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;
using ArExperience.Auth;
using ArExperience.Experiences;
using ArExperience.Models;

namespace ArExperience.UI
{
    public class MainMenuView : MonoBehaviour
    {
        [SerializeField] TMP_Text welcomeText;
        [SerializeField] TMP_Text unlockedCountText;

        [SerializeField] Button myExperiencesButton;
        [SerializeField] Button redeemCodeButton;
        [SerializeField] Button signOutButton;

        [SerializeField] GameObject redeemCodePanel;
        [SerializeField] GameObject experienceLibraryPanel;

        void Start()
        {
            // Navigate directly to a panel if requested from another scene
            if (!string.IsNullOrEmpty(NavigationState.TargetPanel))
            {
                if (NavigationState.TargetPanel == "ExperienceLibraryPanel")
                    OpenLibrary();
                else if (NavigationState.TargetPanel == "RedeemCodePanel")
                    OpenRedeemCode();
                NavigationState.TargetPanel = null;
            }
        }

        void OnEnable()
        {
            myExperiencesButton.onClick.AddListener(OpenLibrary);
            redeemCodeButton.onClick.AddListener(OpenRedeemCode);
            signOutButton.onClick.AddListener(SignOut);

            if (SessionManager.Instance != null)
            {
                SessionManager.Instance.OnUserLoaded += RefreshUI;
                if (SessionManager.Instance.CurrentUser != null)
                    RefreshUI(SessionManager.Instance.CurrentUser);
                else
                    welcomeText.text = "Bienvenido";
            }
            else
            {
                welcomeText.text = "Bienvenido";
            }

            if (ExperienceManager.Instance != null)
                ExperienceManager.Instance.OnExperiencesLoaded += RefreshCount;
        }

        void OnDisable()
        {
            myExperiencesButton.onClick.RemoveListener(OpenLibrary);
            redeemCodeButton.onClick.RemoveListener(OpenRedeemCode);
            signOutButton.onClick.RemoveListener(SignOut);

            if (SessionManager.Instance != null)
                SessionManager.Instance.OnUserLoaded -= RefreshUI;
            if (ExperienceManager.Instance != null)
                ExperienceManager.Instance.OnExperiencesLoaded -= RefreshCount;
        }

        void RefreshUI(UserData user)
        {
            welcomeText.text = $"Bienvenido\n{user.email}";
            unlockedCountText.text = $"Experiencias desbloqueadas: {user.unlockedExperiences.Count}";
        }

        void RefreshCount()
        {
            int count = ExperienceManager.Instance.LoadedExperiences.Count;
            unlockedCountText.text = $"Experiencias desbloqueadas: {count}";
        }

        void OpenLibrary()
        {
            experienceLibraryPanel.SetActive(true);
            gameObject.SetActive(false);
        }

        void OpenRedeemCode()
        {
            redeemCodePanel.SetActive(true);
            gameObject.SetActive(false);
        }

        void SignOut()
        {
            if (SessionManager.Instance != null)
                SessionManager.Instance.SignOut();
            SceneManager.LoadScene("LoginScene");
        }
    }
}
