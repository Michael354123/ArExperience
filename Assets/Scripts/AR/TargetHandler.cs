using UnityEngine;

namespace ArExperience.AR
{
    /// <summary>
    /// Attach to each Image Target prefab inside an experience AssetBundle.
    /// Handles per-target events: show/hide content, play audio, trigger animations.
    /// Requires Vuforia to be installed (ObserverBehaviour on the same GameObject).
    /// </summary>
    public class TargetHandler : MonoBehaviour
    {
        [SerializeField] GameObject contentRoot;
        [SerializeField] AudioSource trackingAudio;
        [SerializeField] Animator contentAnimator;

        void OnEnable()
        {
#if VUFORIA_PRESENT
            var obs = GetComponent<Vuforia.ObserverBehaviour>();
            if (obs != null) obs.OnTargetStatusChanged += OnStatusChanged;
#endif
        }

        void OnDisable()
        {
#if VUFORIA_PRESENT
            var obs = GetComponent<Vuforia.ObserverBehaviour>();
            if (obs != null) obs.OnTargetStatusChanged -= OnStatusChanged;
#endif
        }

#if VUFORIA_PRESENT
        void OnStatusChanged(Vuforia.ObserverBehaviour obs, Vuforia.TargetStatus status)
        {
            bool found = status.Status == Vuforia.Status.TRACKED ||
                         status.Status == Vuforia.Status.EXTENDED_TRACKED;

            if (contentRoot != null) contentRoot.SetActive(found);

            if (found)
            {
                trackingAudio?.Play();
                contentAnimator?.Play("Idle");
            }
            else
            {
                trackingAudio?.Stop();
            }
        }
#endif
    }
}
