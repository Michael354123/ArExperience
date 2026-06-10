using System;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.ResourceManagement.ResourceProviders;
using ArExperience.Models;
using ArExperience.AR;

namespace ArExperience.Experiences
{
    public class ExperienceLoader : MonoBehaviour
    {
        public static ExperienceLoader Instance { get; private set; }

        public event Action<ExperienceData> OnExperienceLoaded;
        public event Action<string, float> OnLoadProgress;
        public event Action<string> OnLoadError;

        SceneInstance? currentSceneInstance;

        void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        public async Task LoadExperience(ExperienceData experience)
        {
            try
            {
                // Unload any previously loaded experience scene first
                await UnloadCurrentExperience();

                bool downloaded = await AddressableDownloader.Instance.IsDownloaded(experience.addressableKey);

                if (!downloaded)
                {
                    AddressableDownloader.Instance.OnDownloadProgress += ReportProgress;
                    await AddressableDownloader.Instance.Download(experience.addressableKey);
                    AddressableDownloader.Instance.OnDownloadProgress -= ReportProgress;
                }

                OnLoadProgress?.Invoke(experience.id, 1f);

                SceneInstance sceneInstance = await AddressableDownloader.Instance.LoadScene(experience.addressableKey);
                currentSceneInstance = sceneInstance;

                VuforiaManager.Instance.LoadExperienceScene(sceneInstance, experience);
                OnExperienceLoaded?.Invoke(experience);
            }
            catch (Exception ex)
            {
                OnLoadError?.Invoke($"Error cargando '{experience.name}': {ex.Message}");
            }
        }

        /// <summary>
        /// Unloads the currently loaded experience scene, if any.
        /// Call this before loading a new experience or when leaving the AR scene.
        /// </summary>
        public async Task UnloadCurrentExperience()
        {
            if (TrackingManager.Instance != null)
                TrackingManager.Instance.ClearExperienceContent();

            if (currentSceneInstance.HasValue)
            {
                await AddressableDownloader.Instance.UnloadScene(currentSceneInstance.Value);
                currentSceneInstance = null;
            }
        }

        void ReportProgress(string key, float progress) =>
            OnLoadProgress?.Invoke(key, progress);
    }
}
