using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Networking;
using TMPro;
using ArExperience.Models;
using ArExperience.Experiences;

namespace ArExperience.UI
{
    public class ExperienceItemView : MonoBehaviour
    {
        [SerializeField] Image thumbnail;
        [SerializeField] TMP_Text nameText;
        [SerializeField] TMP_Text descriptionText;
        [SerializeField] TMP_Text statusText;
        [SerializeField] Button openButton;
        [SerializeField] Slider downloadProgressBar;

        ExperienceData data;

        public void Setup(ExperienceData exp)
        {
            data = exp;
            nameText.text = exp.name;
            descriptionText.text = exp.description;
            openButton.onClick.AddListener(OnOpenClicked);
            StartCoroutine(LoadThumbnail(exp.thumbnailUrl));
            UpdateStatus();
        }

        async void UpdateStatus()
        {
            bool downloaded = await AddressableDownloader.Instance.IsDownloaded(data.addressableKey);
            statusText.text = downloaded ? "Descargado" : "Sin descargar";
            downloadProgressBar.gameObject.SetActive(!downloaded);
        }

        async void OnOpenClicked()
        {
            openButton.interactable = false;
            statusText.text = "Descargando...";

            AddressableDownloader.Instance.OnDownloadProgress += OnProgress;
            await ExperienceLoader.Instance.LoadExperience(data);
            AddressableDownloader.Instance.OnDownloadProgress -= OnProgress;

            openButton.interactable = true;
        }

        void OnProgress(string key, float progress)
        {
            if (key != data.addressableKey) return;
            downloadProgressBar.value = progress;
            statusText.text = $"Descargando... {progress * 100f:0}%";
        }

        IEnumerator LoadThumbnail(string url)
        {
            if (string.IsNullOrEmpty(url)) yield break;
            using var req = UnityWebRequestTexture.GetTexture(url);
            yield return req.SendWebRequest();
            if (req.result == UnityWebRequest.Result.Success)
            {
                var tex = DownloadHandlerTexture.GetContent(req);
                thumbnail.sprite = Sprite.Create(tex,
                    new Rect(0, 0, tex.width, tex.height),
                    new Vector2(0.5f, 0.5f));
            }
        }

        void OnDestroy()
        {
            openButton.onClick.RemoveListener(OnOpenClicked);
        }
    }
}
