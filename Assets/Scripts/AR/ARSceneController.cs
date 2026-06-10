using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;
using ArExperience.AR;
using ArExperience.Models;

namespace ArExperience
{
    public class ARSceneController : MonoBehaviour
    {
        public static ExperienceData PendingExperience;

        [SerializeField] string returnScene = "MainMenuScene";
        [SerializeField] string returnPanel = "ExperienceLibraryPanel";
        [SerializeField] Button backButton;
        [SerializeField] TMP_Text experienceNameText;

        void Awake()
        {
            // Find references dynamically in case scene was reloaded
            if (backButton == null)
                backButton = GameObject.Find("BackButton")?.GetComponent<Button>();
            if (experienceNameText == null)
                experienceNameText = GameObject.Find("ExperienceNameText")?.GetComponent<TMP_Text>();
        }

        void Start()
        {
            if (backButton != null)
            {
                backButton.onClick.RemoveAllListeners();
                backButton.onClick.AddListener(GoBack);
            }

            if (experienceNameText != null && PendingExperience != null)
                experienceNameText.text = PendingExperience.name;

            if (PendingExperience != null && Experiences.ExperienceLoader.Instance != null)
                _ = Experiences.ExperienceLoader.Instance.LoadExperience(PendingExperience);
        }

        async void GoBack()
        {
            if (VuforiaManager.Instance != null)
                VuforiaManager.Instance.StopAR();

            if (Experiences.ExperienceLoader.Instance != null)
                await Experiences.ExperienceLoader.Instance.UnloadCurrentExperience();

            PendingExperience = null;
            NavigationState.TargetPanel = returnPanel;
            SceneManager.LoadScene(returnScene);
        }
    }
}
