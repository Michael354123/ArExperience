using System;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceProviders;
using UnityEngine.SceneManagement;

namespace ArExperience.Experiences
{
    public class AddressableDownloader : MonoBehaviour
    {
        public static AddressableDownloader Instance { get; private set; }

        public event Action<string, float> OnDownloadProgress;
        public event Action<string> OnDownloadComplete;
        public event Action<string, string> OnDownloadError;

        void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        public async Task<long> GetDownloadSize(string addressableKey)
        {
            var handle = Addressables.GetDownloadSizeAsync(addressableKey);
            await handle.Task;
            long size = handle.Result;
            Addressables.Release(handle);
            return size;
        }

        public async Task<bool> IsDownloaded(string addressableKey)
        {
            long size = await GetDownloadSize(addressableKey);
            return size == 0;
        }

        public async Task Download(string addressableKey)
        {
            bool already = await IsDownloaded(addressableKey);
            if (already)
            {
                OnDownloadComplete?.Invoke(addressableKey);
                return;
            }

            var handle = Addressables.DownloadDependenciesAsync(addressableKey, false);

            while (!handle.IsDone)
            {
                float progress = handle.GetDownloadStatus().Percent;
                OnDownloadProgress?.Invoke(addressableKey, progress);
                await Task.Yield();
            }

            if (handle.Status == AsyncOperationStatus.Succeeded)
            {
                OnDownloadComplete?.Invoke(addressableKey);
            }
            else
            {
                string error = handle.OperationException?.Message ?? "Error desconocido";
                OnDownloadError?.Invoke(addressableKey, error);
            }

            Addressables.Release(handle);
        }

        public async Task<GameObject> LoadAsset(string addressableKey)
        {
            var handle = Addressables.LoadAssetAsync<GameObject>(addressableKey);
            await handle.Task;

            if (handle.Status == AsyncOperationStatus.Succeeded)
                return handle.Result;

            string error = handle.OperationException?.Message ?? "Error al cargar asset";
            throw new Exception($"Addressables load failed for '{addressableKey}': {error}");
        }

        /// <summary>
        /// Loads an Addressable scene additively. Used for full experience scenes
        /// (environment, models, animations, etc.) instead of a single prefab.
        /// </summary>
        public async Task<SceneInstance> LoadScene(string addressableKey)
        {
            var handle = Addressables.LoadSceneAsync(addressableKey, LoadSceneMode.Additive);
            await handle.Task;

            if (handle.Status == AsyncOperationStatus.Succeeded)
                return handle.Result;

            string error = handle.OperationException?.Message ?? "Error al cargar escena";
            throw new Exception($"Addressables scene load failed for '{addressableKey}': {error}");
        }

        /// <summary>
        /// Unloads a previously loaded Addressable scene.
        /// </summary>
        public async Task UnloadScene(SceneInstance sceneInstance)
        {
            var handle = Addressables.UnloadSceneAsync(sceneInstance);
            await handle.Task;
        }
    }
}
