using UnityEngine;
using UnityEngine.SceneManagement;
using ArExperience.Models;

namespace ArExperience.AR
{
    /// <summary>
    /// Attach to each Open button's handler or call from ExperienceItemView.
    /// Sets the static handoff and loads the AR scene.
    /// </summary>
    public static class ExperienceAREntry
    {
        public static void Open(ExperienceData experience)
        {
            ARSceneController.PendingExperience = experience;
            SceneManager.LoadScene("ARScene");
        }
    }
}
