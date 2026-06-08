using UnityEngine;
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

        GameObject currentContent;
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

        public void SetExperienceContent(GameObject content, ExperienceData data)
        {
            if (currentContent != null) Destroy(currentContent);

            currentData = data;
            currentContent = content;
            currentContent.SetActive(false);

            if (imageTargetObject != null)
                currentContent.transform.SetParent(imageTargetObject.transform, false);
        }

#if VUFORIA_PRESENT
        void HandleTargetStatusChanged(Vuforia.ObserverBehaviour observer, Vuforia.TargetStatus status)
        {
            bool tracking = status.Status == Vuforia.Status.TRACKED ||
                            status.Status == Vuforia.Status.EXTENDED_TRACKED;

            if (currentContent != null) currentContent.SetActive(tracking);

            if (tracking) OnTargetFound?.Invoke(currentData);
            else          OnTargetLost?.Invoke(currentData);
        }
#endif
    }
}
