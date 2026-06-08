using UnityEngine;
using UnityEditor;
using UnityEditor.AddressableAssets;
using UnityEditor.AddressableAssets.Settings;
using UnityEditor.AddressableAssets.Settings.GroupSchemas;
using UnityEditor.AddressableAssets.Build;
using System.IO;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System;
using Firebase;
using Firebase.Firestore;

namespace ArExperience.Editor
{
    public class ExperiencePublisher : EditorWindow
    {
        // Model
        GameObject modelPrefab;
        string experienceName = "";
        string experienceDescription = "";
        string addressableKey = "";

        // Code generation
        bool generateCode = true;
        string customCode = "";

        // GitHub settings
        string githubToken = "";
        string githubOwner = "Michael354123";
        string githubRepo = "ArExperience";

        // State
        bool isPublishing = false;
        string statusMessage = "";
        MessageType statusType = MessageType.Info;
        string lastGeneratedCode = "";
        bool showAdvanced = false;

        // Firebase
        FirebaseFirestore db;
        bool firebaseReady = false;

        [MenuItem("ArExperience/Experience Publisher")]
        public static void ShowWindow()
        {
            var window = GetWindow<ExperiencePublisher>("Experience Publisher");
            window.minSize = new Vector2(440, 600);
        }

        void OnEnable()
        {
            githubToken = EditorPrefs.GetString("ARX_GitHubToken", "");
            githubOwner = EditorPrefs.GetString("ARX_GitHubOwner", "Michael354123");
            githubRepo  = EditorPrefs.GetString("ARX_GitHubRepo",  "ArExperience");
            InitFirebase();
        }

        async void InitFirebase()
        {
            try
            {
                var status = await FirebaseApp.CheckAndFixDependenciesAsync();
                if (status == DependencyStatus.Available)
                {
                    db = FirebaseFirestore.DefaultInstance;
                    firebaseReady = true;
                    SetStatus("Firebase listo.", MessageType.Info);
                }
                else
                {
                    SetStatus($"Error Firebase: {status}", MessageType.Error);
                }
            }
            catch (System.Exception e)
            {
                SetStatus($"Firebase init: {e.Message}", MessageType.Error);
            }
        }

        void OnGUI()
        {
            GUILayout.Space(8);
            GUILayout.Label("Publicar Nueva Experiencia AR", EditorStyles.boldLabel);

            var prev = GUI.color;
            GUI.color = firebaseReady ? new Color(0.4f, 1f, 0.4f) : new Color(1f, 0.5f, 0.5f);
            GUILayout.Label(firebaseReady ? "● Firebase conectado" : "● Firebase desconectado", EditorStyles.miniLabel);
            GUI.color = prev;

            GUILayout.Space(8);

            // Section 1 — Model
            GUILayout.Label("1. Modelo 3D (Prefab)", EditorStyles.boldLabel);
            modelPrefab = (GameObject)EditorGUILayout.ObjectField("Prefab", modelPrefab, typeof(GameObject), false);
            if (modelPrefab != null && string.IsNullOrEmpty(experienceName))
                experienceName = modelPrefab.name;

            GUILayout.Space(8);

            // Section 2 — Info
            GUILayout.Label("2. Información", EditorStyles.boldLabel);
            experienceName        = EditorGUILayout.TextField("Nombre",      experienceName);
            experienceDescription = EditorGUILayout.TextField("Descripción", experienceDescription);

            if (!string.IsNullOrEmpty(experienceName))
                addressableKey = experienceName.Replace(" ", "") + "Experience";

            EditorGUI.BeginDisabledGroup(true);
            EditorGUILayout.TextField("Addressable Key", addressableKey);
            EditorGUI.EndDisabledGroup();

            GUILayout.Space(8);

            // Section 3 — Code
            GUILayout.Label("3. Código de Canje", EditorStyles.boldLabel);
            generateCode = EditorGUILayout.Toggle("Generar automáticamente", generateCode);
            if (!generateCode)
                customCode = EditorGUILayout.TextField("Código manual", customCode.ToUpper());

            GUILayout.Space(8);

            // Advanced
            showAdvanced = EditorGUILayout.Foldout(showAdvanced, "Configuración GitHub");
            if (showAdvanced)
            {
                EditorGUI.indentLevel++;
                githubToken = EditorGUILayout.PasswordField("GitHub Token", githubToken);
                githubOwner = EditorGUILayout.TextField("Owner",      githubOwner);
                githubRepo  = EditorGUILayout.TextField("Repositorio", githubRepo);
                if (GUILayout.Button("Guardar", GUILayout.Width(80)))
                {
                    EditorPrefs.SetString("ARX_GitHubToken", githubToken);
                    EditorPrefs.SetString("ARX_GitHubOwner", githubOwner);
                    EditorPrefs.SetString("ARX_GitHubRepo",  githubRepo);
                    SetStatus("Configuración guardada.", MessageType.Info);
                }
                EditorGUI.indentLevel--;
            }

            GUILayout.Space(16);

            bool canPublish = firebaseReady
                && modelPrefab != null
                && !string.IsNullOrEmpty(experienceName)
                && !string.IsNullOrEmpty(experienceDescription)
                && !string.IsNullOrEmpty(githubToken)
                && !isPublishing;

            if (string.IsNullOrEmpty(githubToken))
                EditorGUILayout.HelpBox("Abre 'Configuración GitHub' y pega tu Personal Access Token.", MessageType.Warning);

            EditorGUI.BeginDisabledGroup(!canPublish);
            if (GUILayout.Button(isPublishing ? "Publicando..." : "▶  Publicar Experiencia", GUILayout.Height(42)))
                _ = PublishExperience();
            EditorGUI.EndDisabledGroup();

            if (!string.IsNullOrEmpty(lastGeneratedCode))
            {
                GUILayout.Space(8);
                GUILayout.Label("Código generado — clic para copiar:", EditorStyles.miniLabel);
                if (GUILayout.Button(lastGeneratedCode, GUILayout.Height(28)))
                {
                    GUIUtility.systemCopyBuffer = lastGeneratedCode;
                    Debug.Log($"[Publisher] Código copiado: {lastGeneratedCode}");
                }
            }

            if (!string.IsNullOrEmpty(statusMessage))
            {
                GUILayout.Space(6);
                EditorGUILayout.HelpBox(statusMessage, statusType);
            }
        }

        async Task PublishExperience()
        {
            isPublishing = true;
            lastGeneratedCode = "";
            Repaint();

            try
            {
                // ── Step 1: Prepare prefab ──
                SetStatus("Paso 1/5: Preparando prefab...", MessageType.Info);

                string prefabPath = AssetDatabase.GetAssetPath(modelPrefab);
                if (string.IsNullOrEmpty(prefabPath))
                {
                    SetStatus("Error: el objeto no es un asset del proyecto.", MessageType.Error);
                    return;
                }

                if (!prefabPath.EndsWith(".prefab"))
                {
                    if (!AssetDatabase.IsValidFolder("Assets/Prefabs"))
                        AssetDatabase.CreateFolder("Assets", "Prefabs");
                    if (!AssetDatabase.IsValidFolder("Assets/Prefabs/Experiences"))
                        AssetDatabase.CreateFolder("Assets/Prefabs", "Experiences");

                    string newPath = $"Assets/Prefabs/Experiences/{addressableKey}.prefab";
                    var inst = (GameObject)PrefabUtility.InstantiatePrefab(modelPrefab);
                    PrefabUtility.SaveAsPrefabAsset(inst, newPath);
                    DestroyImmediate(inst);
                    AssetDatabase.Refresh();
                    prefabPath = newPath;
                }

                // ── Step 2: Mark as Addressable ──
                SetStatus("Paso 2/5: Configurando Addressable...", MessageType.Info);

                var settings = AddressableAssetSettingsDefaultObject.Settings;
                if (settings == null)
                {
                    SetStatus("Addressables no inicializado.\nVe a Window > Asset Management > Addressables > Groups.", MessageType.Error);
                    return;
                }

                var group = settings.FindGroup("Experiences") ??
                    settings.CreateGroup("Experiences", false, false, true,
                        null, typeof(BundledAssetGroupSchema), typeof(ContentUpdateGroupSchema));

                var schema = group.GetSchema<BundledAssetGroupSchema>();
                if (schema != null)
                {
                    schema.BuildPath.SetVariableByName(settings, AddressableAssetSettings.kRemoteBuildPath);
                    schema.LoadPath.SetVariableByName(settings, AddressableAssetSettings.kRemoteLoadPath);
                    schema.BundleMode = BundledAssetGroupSchema.BundlePackingMode.PackSeparately;
                }

                string guid = AssetDatabase.AssetPathToGUID(prefabPath);
                var entry = settings.CreateOrMoveEntry(guid, group);
                entry.address = addressableKey;
                settings.SetDirty(AddressableAssetSettings.ModificationEvent.EntryMoved, entry, true);
                AssetDatabase.SaveAssets();

                // ── Step 3: Build Addressables ──
                SetStatus("Paso 3/5: Construyendo bundle... (1-2 min)", MessageType.Info);

                AddressableAssetSettings.BuildPlayerContent(out AddressablesPlayerBuildResult buildResult);

                if (!string.IsNullOrEmpty(buildResult.Error))
                {
                    SetStatus($"Error en build: {buildResult.Error}", MessageType.Error);
                    return;
                }

                // ── Step 4: Upload to GitHub Release ──
                SetStatus("Paso 4/5: Subiendo a GitHub Release...", MessageType.Info);

                string buildOutputPath = Path.Combine(
                    Path.GetDirectoryName(Application.dataPath),
                    "ServerData",
                    EditorUserBuildSettings.activeBuildTarget.ToString());

                if (!Directory.Exists(buildOutputPath))
                {
                    SetStatus($"No se encontró la carpeta de build:\n{buildOutputPath}", MessageType.Error);
                    return;
                }

                string releaseTag = $"addressables-{System.DateTime.UtcNow:yyyyMMdd-HHmmss}";
                string releaseId  = await CreateGitHubRelease(releaseTag, $"Addressables build - {experienceName}");

                if (string.IsNullOrEmpty(releaseId))
                {
                    SetStatus("Error al crear GitHub Release.", MessageType.Error);
                    return;
                }

                // Upload each file and collect download URLs
                var fileUrls = new Dictionary<string, string>(); // filename -> download_url
                foreach (string filePath in Directory.GetFiles(buildOutputPath, "*", SearchOption.AllDirectories))
                {
                    string fileName = Path.GetFileName(filePath);
                    SetStatus($"Paso 4/5: Subiendo {fileName}...", MessageType.Info);
                    string downloadUrl = await UploadFileToRelease(releaseId, filePath, fileName);
                    if (!string.IsNullOrEmpty(downloadUrl))
                        fileUrls[fileName] = downloadUrl;
                }

                // Find catalog and bundle URLs
                string catalogUrl = "";
                string bundleUrl  = "";
                foreach (var kv in fileUrls)
                {
                    if (kv.Key.EndsWith("catalog.json")) catalogUrl = kv.Value;
                    if (kv.Key.Contains(addressableKey.ToLower()) && kv.Key.EndsWith(".bundle"))
                        bundleUrl = kv.Value;
                }

                // Update Addressables remote load path profile
                UpdateAddressablesRemotePath(settings, releaseTag);

                // ── Step 5: Firestore ──
                SetStatus("Paso 5/5: Registrando en Firestore...", MessageType.Info);

                string experienceId = System.Guid.NewGuid().ToString("N").Substring(0, 8).ToUpper();
                string code = generateCode ? GenerateCode() : customCode.ToUpper().Trim();
                long   version = System.DateTimeOffset.UtcNow.ToUnixTimeSeconds();

                await db.Collection("experiences").Document(experienceId).SetAsync(new Dictionary<string, object>
                {
                    { "id",             experienceId },
                    { "name",           experienceName },
                    { "description",    experienceDescription },
                    { "addressableKey", addressableKey },
                    { "thumbnailUrl",   "" },
                    { "version",        version },
                    { "bundleUrl",      bundleUrl },
                    { "catalogUrl",     catalogUrl },
                    { "releaseTag",     releaseTag }
                });

                await db.Collection("codes").Document(code).SetAsync(new Dictionary<string, object>
                {
                    { "code",         code },
                    { "experienceId", experienceId },
                    { "active",       true }
                });

                // ── Done ──
                lastGeneratedCode = code;
                SetStatus(
                    $"✓ Publicado exitosamente!\n\n" +
                    $"Nombre: {experienceName}\n" +
                    $"ID: {experienceId}\n" +
                    $"Código de canje: {code}\n" +
                    $"Release: {releaseTag}\n" +
                    $"Archivos subidos: {fileUrls.Count}\n\n" +
                    $"Haz clic en el botón del código para copiarlo.",
                    MessageType.Info);

                modelPrefab = null;
                experienceName = "";
                experienceDescription = "";
                addressableKey = "";
            }
            catch (System.Exception e)
            {
                SetStatus($"Error: {e.Message}", MessageType.Error);
                Debug.LogException(e);
            }
            finally
            {
                isPublishing = false;
                Repaint();
            }
        }

        async Task<string> CreateGitHubRelease(string tag, string name)
        {
            using var client = new HttpClient();
            client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", githubToken);
            client.DefaultRequestHeaders.UserAgent.ParseAdd("ArExperiencePublisher/1.0");
            client.DefaultRequestHeaders.Accept.ParseAdd("application/vnd.github+json");

            var body = new { tag_name = tag, name = name, body = "Auto-generated Addressables build.", draft = false, prerelease = false };
            var json = Newtonsoft.Json.JsonConvert.SerializeObject(body);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await client.PostAsync(
                $"https://api.github.com/repos/{githubOwner}/{githubRepo}/releases", content);

            if (!response.IsSuccessStatusCode)
            {
                string err = await response.Content.ReadAsStringAsync();
                Debug.LogError($"[Publisher] GitHub release error: {err}");
                return null;
            }

            string respJson = await response.Content.ReadAsStringAsync();
            var obj = Newtonsoft.Json.JsonConvert.DeserializeObject<Newtonsoft.Json.Linq.JObject>(respJson);
            return obj["id"]?.ToString();
        }

        async Task<string> UploadFileToRelease(string releaseId, string filePath, string fileName)
        {
            using var client = new HttpClient();
            client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", githubToken);
            client.DefaultRequestHeaders.UserAgent.ParseAdd("ArExperiencePublisher/1.0");
            client.DefaultRequestHeaders.Accept.ParseAdd("application/vnd.github+json");

            byte[] fileBytes = File.ReadAllBytes(filePath);
            var content = new ByteArrayContent(fileBytes);
            content.Headers.ContentType = new MediaTypeHeaderValue("application/octet-stream");

            string uploadUrl =
                $"https://uploads.github.com/repos/{githubOwner}/{githubRepo}/releases/{releaseId}/assets?name={Uri.EscapeDataString(fileName)}";

            var response = await client.PostAsync(uploadUrl, content);

            if (!response.IsSuccessStatusCode)
            {
                string err = await response.Content.ReadAsStringAsync();
                Debug.LogWarning($"[Publisher] Upload {fileName} failed: {err}");
                return null;
            }

            string respJson = await response.Content.ReadAsStringAsync();
            var obj = Newtonsoft.Json.JsonConvert.DeserializeObject<Newtonsoft.Json.Linq.JObject>(respJson);
            return obj["browser_download_url"]?.ToString();
        }

        void UpdateAddressablesRemotePath(AddressableAssetSettings settings, string releaseTag)
        {
            // Remote load path points to GitHub Release raw download
            string loadPath = $"https://github.com/{githubOwner}/{githubRepo}/releases/download/{releaseTag}/[filename]";
            string buildPath = "ServerData/[BuildTarget]";

            var profileId = settings.activeProfileId;
            try
            {
                settings.profileSettings.SetValue(profileId, AddressableAssetSettings.kRemoteBuildPath, buildPath);
                settings.profileSettings.SetValue(profileId, AddressableAssetSettings.kRemoteLoadPath,  loadPath);
                settings.SetDirty(AddressableAssetSettings.ModificationEvent.ProfileModified, null, true);
                AssetDatabase.SaveAssets();
            }
            catch (System.Exception e)
            {
                Debug.LogWarning($"[Publisher] Could not update Addressables remote path: {e.Message}");
            }
        }

        void SetStatus(string msg, MessageType type)
        {
            statusMessage = msg;
            statusType    = type;
            Repaint();
        }

        string GenerateCode()
        {
            const string chars = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";
            var rng = new System.Random();
            var code = new char[8];
            for (int i = 0; i < 8; i++) code[i] = chars[rng.Next(chars.Length)];
            return new string(code);
        }
    }
}
