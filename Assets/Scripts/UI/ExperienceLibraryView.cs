using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using ArExperience.Experiences;
using ArExperience.Models;

namespace ArExperience.UI
{
    public class ExperienceLibraryView : MonoBehaviour
    {
        [SerializeField] Transform contentContainer;
        [SerializeField] ExperienceItemView itemPrefab;
        [SerializeField] Button backButton;
        [SerializeField] GameObject mainMenuPanel;
        [SerializeField] GameObject emptyStateLabel;

        readonly List<ExperienceItemView> spawnedItems = new();

        void OnEnable()
        {
            backButton.onClick.AddListener(GoBack);

            if (ExperienceManager.Instance != null)
            {
                ExperienceManager.Instance.OnExperiencesLoaded += RefreshList;
            }
            RefreshList();
        }

        void OnDisable()
        {
            backButton.onClick.RemoveListener(GoBack);
            if (ExperienceManager.Instance != null)
                ExperienceManager.Instance.OnExperiencesLoaded -= RefreshList;

            // Limpiar items al desactivar para evitar duplicados al reabrir
            foreach (var item in spawnedItems)
                if (item != null) Destroy(item.gameObject);
            spawnedItems.Clear();

            // Limpiar items inline (CreateSimpleItem)
            foreach (Transform child in contentContainer)
                Destroy(child.gameObject);
        }

        void RefreshList()
        {
            if (ExperienceManager.Instance == null) return;

            foreach (var item in spawnedItems)
                Destroy(item.gameObject);
            spawnedItems.Clear();

            var experiences = ExperienceManager.Instance.LoadedExperiences;
            emptyStateLabel.SetActive(experiences.Count == 0);

            foreach (var exp in experiences)
            {
                if (itemPrefab != null)
                {
                    var item = Instantiate(itemPrefab, contentContainer);
                    item.Setup(exp);
                    spawnedItems.Add(item);
                }
                else
                {
                    // Fallback: create simple item inline
                    CreateSimpleItem(exp);
                }
            }
        }

        void CreateSimpleItem(ArExperience.Models.ExperienceData exp)
        {
            // Card container
            var go = new GameObject(exp.name);
            go.transform.SetParent(contentContainer, false);
            var img = go.AddComponent<UnityEngine.UI.Image>();
            img.color = new Color(0.1f, 0.1f, 0.1f);
            var rt = go.GetComponent<RectTransform>();
            rt.sizeDelta = new Vector2(860, 130);
            var le = go.AddComponent<UnityEngine.UI.LayoutElement>();
            le.preferredHeight = 130;
            le.flexibleWidth = 1;

            // Name text
            var nameGO = new GameObject("Name");
            nameGO.transform.SetParent(go.transform, false);
            var nameTxt = nameGO.AddComponent<TMPro.TextMeshProUGUI>();
            nameTxt.text = exp.name;
            nameTxt.fontSize = 26;
            nameTxt.fontStyle = TMPro.FontStyles.Bold;
            nameTxt.color = Color.white;
            nameTxt.alignment = TMPro.TextAlignmentOptions.MidlineLeft;
            var nameRt = nameGO.GetComponent<RectTransform>();
            nameRt.anchorMin = new Vector2(0, 0.5f);
            nameRt.anchorMax = Vector2.one;
            nameRt.offsetMin = new Vector2(20, 0);
            nameRt.offsetMax = new Vector2(-180, 0);

            // Description text
            var descGO = new GameObject("Desc");
            descGO.transform.SetParent(go.transform, false);
            var descTxt = descGO.AddComponent<TMPro.TextMeshProUGUI>();
            descTxt.text = exp.description;
            descTxt.fontSize = 18;
            descTxt.color = new Color(0.5f, 0.5f, 0.5f);
            descTxt.alignment = TMPro.TextAlignmentOptions.MidlineLeft;
            var descRt = descGO.GetComponent<RectTransform>();
            descRt.anchorMin = Vector2.zero;
            descRt.anchorMax = new Vector2(1, 0.5f);
            descRt.offsetMin = new Vector2(20, 0);
            descRt.offsetMax = new Vector2(-180, 0);

            // Open button
            var btnGO = new GameObject("OpenButton");
            btnGO.transform.SetParent(go.transform, false);
            var btnImg = btnGO.AddComponent<UnityEngine.UI.Image>();
            btnImg.color = new Color(0f, 0.85f, 0.85f);
            var btn = btnGO.AddComponent<UnityEngine.UI.Button>();
            var btnRt = btnGO.GetComponent<RectTransform>();
            btnRt.anchorMin = new Vector2(1, 0.5f);
            btnRt.anchorMax = new Vector2(1, 0.5f);
            btnRt.pivot = new Vector2(1, 0.5f);
            btnRt.anchoredPosition = new Vector2(-15, 0);
            btnRt.sizeDelta = new Vector2(150, 70);

            var btnTxtGO = new GameObject("Text");
            btnTxtGO.transform.SetParent(btnGO.transform, false);
            var btnTxt = btnTxtGO.AddComponent<TMPro.TextMeshProUGUI>();
            btnTxt.text = "Abrir";
            btnTxt.fontSize = 22;
            btnTxt.fontStyle = TMPro.FontStyles.Bold;
            btnTxt.color = new Color(0.05f, 0.05f, 0.05f);
            btnTxt.alignment = TMPro.TextAlignmentOptions.Center;
            var btnTxtRt = btnTxtGO.GetComponent<RectTransform>();
            btnTxtRt.anchorMin = Vector2.zero;
            btnTxtRt.anchorMax = Vector2.one;
            btnTxtRt.offsetMin = btnTxtRt.offsetMax = Vector2.zero;

            var expData = exp;
            btn.onClick.AddListener(() => ArExperience.AR.ExperienceAREntry.Open(expData));
        }

        void GoBack()
        {
            gameObject.SetActive(false);
            mainMenuPanel.SetActive(true);
        }
    }
}
