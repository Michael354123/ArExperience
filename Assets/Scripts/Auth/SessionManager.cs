using System;
using UnityEngine;
using Firebase.Auth;
using ArExperience.Firebase;
using ArExperience.Models;

namespace ArExperience.Auth
{
    public class SessionManager : MonoBehaviour
    {
        public static SessionManager Instance { get; private set; }

        public UserData CurrentUser { get; private set; }
        public FirebaseUser FirebaseUser => FirebaseManager.Instance.Auth.CurrentUser;
        public bool IsLoggedIn => FirebaseUser != null;

        public event Action<UserData> OnUserLoaded;
        public event Action OnUserSignedOut;

        void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        void OnEnable()
        {
            FirebaseManager.Instance.OnFirebaseReady += HandleFirebaseReady;
        }

        void OnDisable()
        {
            if (FirebaseManager.Instance != null)
                FirebaseManager.Instance.OnFirebaseReady -= HandleFirebaseReady;
        }

        async void HandleFirebaseReady()
        {
            FirebaseManager.Instance.Auth.StateChanged += OnAuthStateChanged;

            if (IsLoggedIn)
                await LoadCurrentUser();
        }

        async void OnAuthStateChanged(object sender, EventArgs e)
        {
            if (IsLoggedIn)
                await LoadCurrentUser();
            else
            {
                CurrentUser = null;
                OnUserSignedOut?.Invoke();
            }
        }

        async System.Threading.Tasks.Task LoadCurrentUser()
        {
            CurrentUser = await FirestoreService.Instance.GetUser(FirebaseUser.UserId);
            if (CurrentUser == null)
            {
                CurrentUser = new UserData { userId = FirebaseUser.UserId, email = FirebaseUser.Email };
                await FirestoreService.Instance.CreateUser(CurrentUser);
            }
            OnUserLoaded?.Invoke(CurrentUser);
        }

        public void SignOut()
        {
            FirebaseManager.Instance.Auth.SignOut();
        }

        public async System.Threading.Tasks.Task RefreshUser()
        {
            if (!IsLoggedIn) return;
            await LoadCurrentUser();
        }
    }
}
