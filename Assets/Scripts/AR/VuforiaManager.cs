using UnityEngine;
using UnityEngine.ResourceManagement.ResourceProviders;
using ArExperience.Models;

namespace ArExperience.AR
{
    /// <summary>
    /// Manages the Vuforia lifecycle and bridges loaded experience scenes
    /// with the active Image Target in the AR scene.
    /// Vuforia is initialized automatically when VuforiaBehaviour is present in the scene.
    /// </summary>
    public class VuforiaManager : MonoBehaviour
    {
        public static VuforiaManager Instance { get; private set; }

        public bool IsTrackingActive { get; private set; }

        void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            // No DontDestroyOnLoad — AR managers live only in ARScene
        }

        public void StartAR()
        {
            IsTrackingActive = true;

#if VUFORIA_PRESENT
            var vuforia = FindFirstObjectByType<Vuforia.VuforiaBehaviour>();
            if (vuforia != null) vuforia.enabled = true;
#endif
            Debug.Log("[VuforiaManager] AR Started.");
        }

        public void StopAR()
        {
            IsTrackingActive = false;

#if VUFORIA_PRESENT
            var vuforia = FindFirstObjectByType<Vuforia.VuforiaBehaviour>();
            if (vuforia != null) vuforia.enabled = false;
#endif
            Debug.Log("[VuforiaManager] AR Stopped.");
        }

        public void LoadExperienceScene(SceneInstance sceneInstance, ExperienceData data)
        {
            TrackingManager.Instance.SetExperienceScene(sceneInstance, data);
            StartAR();
        }
    }
}
