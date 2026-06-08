using System;
using System.Threading.Tasks;
using UnityEngine;
using Firebase;
using Firebase.Auth;
using Firebase.Firestore;
using Firebase.Extensions;

namespace ArExperience.Firebase
{
    public class FirebaseManager : MonoBehaviour
    {
        public static FirebaseManager Instance { get; private set; }

        public FirebaseApp App { get; private set; }
        public FirebaseAuth Auth { get; private set; }
        public FirebaseFirestore Firestore { get; private set; }

        public bool IsInitialized { get; private set; }

        public event Action OnFirebaseReady;
        public event Action<string> OnFirebaseError;

        void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        void Start()
        {
            InitializeFirebase();
        }

        void InitializeFirebase()
        {
            FirebaseApp.CheckAndFixDependenciesAsync().ContinueWithOnMainThread(task =>
            {
                if (task.Result == DependencyStatus.Available)
                {
                    App = FirebaseApp.DefaultInstance;
                    Auth = FirebaseAuth.DefaultInstance;
                    Firestore = FirebaseFirestore.DefaultInstance;
                    IsInitialized = true;
                    OnFirebaseReady?.Invoke();
                    Debug.Log("Firebase initialized successfully.");
                }
                else
                {
                    string error = $"Firebase dependencies unavailable: {task.Result}";
                    Debug.LogError(error);
                    OnFirebaseError?.Invoke(error);
                }
            });
        }
    }
}
