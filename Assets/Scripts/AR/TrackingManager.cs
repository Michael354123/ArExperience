using UnityEngine;
using UnityEngine.ResourceManagement.ResourceProviders;
using ArExperience.Models;

namespace ArExperience.AR
{
    public class TrackingManager : MonoBehaviour
    {
        public static TrackingManager Instance { get; private set; }

        /// <summary>
        /// Assign the ImageTarget GameObject that has ObserverBehaviour attached.
        /// </summary>
        [SerializeField] GameObject imageTargetObject;

        GameObject contentRoot;
        ExperienceData currentData;

        public event System.Action<ExperienceData> OnTargetFound;
        public event System.Action<ExperienceData> OnTargetLost;

        void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
        }

        void OnEnable()
        {
#if VUFORIA_PRESENT
            if (imageTargetObject != null)
            {
                var obs = imageTargetObject.GetComponent<Vuforia.ObserverBehaviour>();
                if (obs != null) obs.OnTargetStatusChanged += HandleTargetStatusChanged;
            }
#endif
        }

        void OnDisable()
        {
#if VUFORIA_PRESENT
            if (imageTargetObject != null)
            {
                var obs = imageTargetObject.GetComponent<Vuforia.ObserverBehaviour>();
                if (obs != null) obs.OnTargetStatusChanged -= HandleTargetStatusChanged;
            }
#endif
        }

        /// <summary>
        /// Takes the root GameObjects of an additively loaded experience scene
        /// and parents them under the ImageTarget so they track the marker.
        /// </summary>
        public void SetExperienceScene(SceneInstance sceneInstance, ExperienceData data)
        {
            ClearExperienceContent();

            currentData = data;
            contentRoot = new GameObject($"ExperienceContent_{data.id}");

            if (imageTargetObject != null)
                contentRoot.transform.SetParent(imageTargetObject.transform, false);

            var roots = sceneInstance.Scene.GetRootGameObjects();
            foreach (var root in roots)
                root.transform.SetParent(contentRoot.transform, false);

            StripConflictingComponents(contentRoot);

            contentRoot.SetActive(false);
        }

        /// <summary>
        /// Safety net for experience scenes authored by other developers:
        /// removes/disables components that would conflict with the AR camera
        /// and audio setup of the host ARScene (extra cameras, audio listeners,
        /// and event systems).
        /// </summary>
        void StripConflictingComponents(GameObject root)
        {
            var cameras = root.GetComponentsInChildren<Camera>(true);
            foreach (var cam in cameras)
            {
                Debug.LogWarning($"[TrackingManager] Removing extra Camera '{cam.name}' from experience content. " +
                                  "Experience scenes should not include their own camera.");
                Object.Destroy(cam);
            }

            var listeners = root.GetComponentsInChildren<AudioListener>(true);
            foreach (var listener in listeners)
            {
                Debug.LogWarning($"[TrackingManager] Removing extra AudioListener from '{listener.name}'. " +
                                  "Only one AudioListener may exist in the scene.");
                Object.Destroy(listener);
            }

            var eventSystems = root.GetComponentsInChildren<UnityEngine.EventSystems.EventSystem>(true);
            foreach (var es in eventSystems)
            {
                Debug.LogWarning($"[TrackingManager] Removing extra EventSystem from '{es.name}'.");
                Object.Destroy(es.gameObject);
            }
        }

        /// <summary>
        /// Destroys the currently displayed experience content (if any).
        /// The underlying Addressable scene must be unloaded separately
        /// via ExperienceLoader.UnloadCurrentExperience().
        /// </summary>
        public void ClearExperienceContent()
        {
            if (contentRoot != null) Destroy(contentRoot);
            contentRoot = null;
            currentData = null;
        }

#if VUFORIA_PRESENT
        void HandleTargetStatusChanged(Vuforia.ObserverBehaviour observer, Vuforia.TargetStatus status)
        {
            bool tracking = status.Status == Vuforia.Status.TRACKED ||
                            status.Status == Vuforia.Status.EXTENDED_TRACKED;

            if (contentRoot != null) contentRoot.SetActive(tracking);

            if (tracking) OnTargetFound?.Invoke(currentData);
            else          OnTargetLost?.Invoke(currentData);
        }
#endif
    }
}
