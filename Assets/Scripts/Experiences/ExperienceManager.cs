using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using ArExperience.Models;
using ArExperience.Firebase;
using ArExperience.Auth;

namespace ArExperience.Experiences
{
    public class ExperienceManager : MonoBehaviour
    {
        public static ExperienceManager Instance { get; private set; }

        public List<ExperienceData> LoadedExperiences { get; private set; } = new();

        public event Action OnExperiencesLoaded;
        public event Action<string> OnError;

        void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        void OnEnable()
        {
            SessionManager.Instance.OnUserLoaded += HandleUserLoaded;
        }

        void OnDisable()
        {
            if (SessionManager.Instance != null)
                SessionManager.Instance.OnUserLoaded -= HandleUserLoaded;
        }

        async void HandleUserLoaded(UserData user)
        {
            await LoadUserExperiences(user);
        }

        public async Task LoadUserExperiences(UserData user)
        {
            if (user.unlockedExperiences == null || user.unlockedExperiences.Count == 0)
            {
                LoadedExperiences = new List<ExperienceData>();
                OnExperiencesLoaded?.Invoke();
                return;
            }

            try
            {
                LoadedExperiences = await FirestoreService.Instance.GetExperiences(user.unlockedExperiences);
                OnExperiencesLoaded?.Invoke();
            }
            catch (Exception ex)
            {
                OnError?.Invoke($"Error cargando experiencias: {ex.Message}");
            }
        }

        public async Task<string> RedeemCode(string code)
        {
            code = code.Trim().ToUpper();

            CodeData codeData = await FirestoreService.Instance.GetCode(code);

            if (codeData == null)
                return "Código no encontrado.";
            if (!codeData.active)
                return "Este código está deshabilitado.";

            var user = SessionManager.Instance?.CurrentUser;
            if (user == null)
                return "No hay sesión activa. Inicia sesión primero.";

            if (user.unlockedExperiences.Contains(codeData.experienceId))
                return "Ya canjeaste este código anteriormente.";

            await FirestoreService.Instance.AddUnlockedExperience(user.userId, codeData.experienceId);
            await SessionManager.Instance.RefreshUser();

            var newExp = await FirestoreService.Instance.GetExperience(codeData.experienceId);
            if (newExp != null && !LoadedExperiences.Exists(e => e.id == newExp.id))
                LoadedExperiences.Add(newExp);

            OnExperiencesLoaded?.Invoke();
            return null; // null = success
        }
    }
}
