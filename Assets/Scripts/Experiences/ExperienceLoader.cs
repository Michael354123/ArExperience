using System;
using System.Threading.Tasks;
using UnityEngine;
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
                bool downloaded = await AddressableDownloader.Instance.IsDownloaded(experience.addressableKey);

                if (!downloaded)
                {
                    AddressableDownloader.Instance.OnDownloadProgress += ReportProgress;
                    await AddressableDownloader.Instance.Download(experience.addressableKey);
                    AddressableDownloader.Instance.OnDownloadProgress -= ReportProgress;
                }

                OnLoadProgress?.Invoke(experience.id, 1f);

                GameObject prefab = await AddressableDownloader.Instance.LoadAsset(experience.addressableKey);
                GameObject instance = Instantiate(prefab);

                VuforiaManager.Instance.LoadExperienceTarget(instance, experience);
                OnExperienceLoaded?.Invoke(experience);
            }
            catch (Exception ex)
            {
                OnLoadError?.Invoke($"Error cargando '{experience.name}': {ex.Message}");
            }
        }

        void ReportProgress(string key, float progress) =>
            OnLoadProgress?.Invoke(key, progress);
    }
}
