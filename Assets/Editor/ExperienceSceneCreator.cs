using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using System.IO;

namespace ArExperience.Editor
{
    /// <summary>
    /// Creates example experience scenes ready to be published with ExperiencePublisher.
    /// Each scene contains the model centered at the origin plus a basic light setup,
    /// since it will be loaded additively and parented to the AR Image Target.
    /// </summary>
    public static class ExperienceSceneCreator
    {
        [MenuItem("ArExperience/Create Example Scene/Arbol de Navidad")]
        public static void CreateArbolScene()
        {
            CreateExperienceScene(
                "Assets/Prefabs/arbolExperience.prefab",
                "Assets/Scenes/Experiences/ArbolExperience.unity",
                scale: 0.15f,
                rotationY: 0f);
        }

        [MenuItem("ArExperience/Create Example Scene/Earth")]
        public static void CreateEarthScene()
        {
            CreateExperienceScene(
                "Assets/Prefabs/EarthExperience.prefab",
                "Assets/Scenes/Experiences/EarthExperience.unity",
                scale: 0.1f,
                rotationY: 0f);
        }

        static void CreateExperienceScene(string prefabPath, string scenePath, float scale, float rotationY)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
            if (prefab == null)
            {
                EditorUtility.DisplayDialog("Error", $"No se encontró el prefab en:\n{prefabPath}", "OK");
                return;
            }

            // Ensure target folder exists
            string dir = Path.GetDirectoryName(scenePath).Replace("\\", "/");
            EnsureFolder(dir);

            // Create a new empty scene (not added to build settings)
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            // Place model instance at origin
            var instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab, scene);
            instance.transform.position = Vector3.zero;
            instance.transform.rotation = Quaternion.Euler(0f, rotationY, 0f);
            instance.transform.localScale = Vector3.one * scale;

            // Add a directional light so the model is visible when loaded additively
            var lightGO = new GameObject("ExperienceLight");
            SceneManager.MoveGameObjectToScene(lightGO, scene);
            var light = lightGO.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.2f;
            light.transform.rotation = Quaternion.Euler(50f, -30f, 0f);

            // Save scene
            bool saved = EditorSceneManager.SaveScene(scene, scenePath);
            if (saved)
            {
                EditorUtility.DisplayDialog("Listo",
                    $"Escena creada en:\n{scenePath}\n\n" +
                    "Ábrela en el Experience Publisher para publicarla.",
                    "OK");
                EditorGUIUtility.PingObject(AssetDatabase.LoadAssetAtPath<Object>(scenePath));
            }
            else
            {
                EditorUtility.DisplayDialog("Error", "No se pudo guardar la escena.", "OK");
            }
        }

        static void EnsureFolder(string folderPath)
        {
            if (AssetDatabase.IsValidFolder(folderPath)) return;

            string[] parts = folderPath.Split('/');
            string current = parts[0];
            for (int i = 1; i < parts.Length; i++)
            {
                string next = $"{current}/{parts[i]}";
                if (!AssetDatabase.IsValidFolder(next))
                    AssetDatabase.CreateFolder(current, parts[i]);
                current = next;
            }
        }
    }
}
