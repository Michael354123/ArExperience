using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using Firebase.Firestore;
using Firebase.Extensions;
using ArExperience.Models;

namespace ArExperience.Firebase
{
    public class FirestoreService : MonoBehaviour
    {
        public static FirestoreService Instance { get; private set; }

        const string COLLECTION_USERS = "users";
        const string COLLECTION_EXPERIENCES = "experiences";
        const string COLLECTION_CODES = "codes";

        void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        FirebaseFirestore DB => FirebaseManager.Instance.Firestore;

        // ── Users ──────────────────────────────────────────────────────────────

        public async Task CreateUser(UserData user)
        {
            var dict = new Dictionary<string, object>
            {
                { "userId", user.userId },
                { "email", user.email },
                { "unlockedExperiences", user.unlockedExperiences }
            };
            await DB.Collection(COLLECTION_USERS).Document(user.userId).SetAsync(dict);
        }

        public async Task<UserData> GetUser(string userId)
        {
            var snap = await DB.Collection(COLLECTION_USERS).Document(userId).GetSnapshotAsync();
            if (!snap.Exists) return null;

            return new UserData
            {
                userId = snap.GetValue<string>("userId"),
                email = snap.GetValue<string>("email"),
                unlockedExperiences = snap.GetValue<List<string>>("unlockedExperiences") ?? new List<string>()
            };
        }

        public async Task AddUnlockedExperience(string userId, string experienceId)
        {
            var docRef = DB.Collection(COLLECTION_USERS).Document(userId);
            await docRef.UpdateAsync("unlockedExperiences", FieldValue.ArrayUnion(experienceId));
        }

        // ── Codes ──────────────────────────────────────────────────────────────

        public async Task<CodeData> GetCode(string code)
        {
            var snap = await DB.Collection(COLLECTION_CODES).Document(code).GetSnapshotAsync();
            if (!snap.Exists) return null;

            return new CodeData
            {
                code = snap.GetValue<string>("code"),
                experienceId = snap.GetValue<string>("experienceId"),
                active = snap.GetValue<bool>("active")
            };
        }

        // ── Experiences ────────────────────────────────────────────────────────

        public async Task<ExperienceData> GetExperience(string experienceId)
        {
            var snap = await DB.Collection(COLLECTION_EXPERIENCES).Document(experienceId).GetSnapshotAsync();
            if (!snap.Exists) return null;
            return SnapshotToExperience(snap);
        }

        public async Task<List<ExperienceData>> GetExperiences(List<string> ids)
        {
            var results = new List<ExperienceData>();
            foreach (var id in ids)
            {
                var exp = await GetExperience(id);
                if (exp != null) results.Add(exp);
            }
            return results;
        }

        ExperienceData SnapshotToExperience(DocumentSnapshot snap) => new ExperienceData
        {
            id = snap.GetValue<string>("id"),
            name = snap.GetValue<string>("name"),
            description = snap.GetValue<string>("description"),
            thumbnailUrl = snap.GetValue<string>("thumbnailUrl"),
            addressableKey = snap.GetValue<string>("addressableKey"),
            version = snap.GetValue<long>("version")
        };
    }
}
