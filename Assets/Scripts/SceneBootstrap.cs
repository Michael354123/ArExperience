using UnityEngine;
using ArExperience.Firebase;
using ArExperience.Auth;
using ArExperience.Experiences;

namespace ArExperience
{
    /// <summary>
    /// Attach to every scene that needs managers.
    /// In production the managers come from BootstrapScene (DontDestroyOnLoad).
    /// In Editor Play Mode (starting from any scene) this creates them on the fly.
    /// </summary>
    [DefaultExecutionOrder(-100)]
    public class SceneBootstrap : MonoBehaviour
    {
        void Awake()
        {
            if (FirebaseManager.Instance != null) return; // already bootstrapped

            var go = new GameObject("AppManagers [Auto]");
            DontDestroyOnLoad(go);

            go.AddComponent<FirebaseManager>();
            go.AddComponent<FirestoreService>();
            go.AddComponent<SessionManager>();
            go.AddComponent<LoginManager>();
            go.AddComponent<RegisterManager>();
            go.AddComponent<ExperienceManager>();
            go.AddComponent<AddressableDownloader>();
            go.AddComponent<ExperienceLoader>();
        }
    }
}
