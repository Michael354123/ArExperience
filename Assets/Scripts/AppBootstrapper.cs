using UnityEngine;
using UnityEngine.SceneManagement;
using ArExperience.Firebase;
using ArExperience.Auth;

namespace ArExperience
{
    /// <summary>
    /// Entry point. Lives in a persistent "Bootstrap" scene that loads first.
    /// Waits for Firebase, then routes to Login or MainMenu based on auth state.
    /// </summary>
    public class AppBootstrapper : MonoBehaviour
    {
        [SerializeField] string loginScene = "LoginScene";
        [SerializeField] string mainMenuScene = "MainMenuScene";

        void OnEnable()
        {
            FirebaseManager.Instance.OnFirebaseReady += HandleFirebaseReady;
            FirebaseManager.Instance.OnFirebaseError += HandleFirebaseError;
        }

        void OnDisable()
        {
            if (FirebaseManager.Instance != null)
            {
                FirebaseManager.Instance.OnFirebaseReady -= HandleFirebaseReady;
                FirebaseManager.Instance.OnFirebaseError -= HandleFirebaseError;
            }
        }

        void HandleFirebaseReady()
        {
            bool loggedIn = SessionManager.Instance.IsLoggedIn;
            SceneManager.LoadScene(loggedIn ? mainMenuScene : loginScene);
        }

        void HandleFirebaseError(string error)
        {
            Debug.LogError($"Firebase init failed: {error}");
            // Show error UI in a real build
        }
    }
}
