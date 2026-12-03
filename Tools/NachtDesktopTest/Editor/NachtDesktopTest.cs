using System;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;

namespace Ticksy.NachtTesting.Editor
{
    [InitializeOnLoad]
    public static class NachtDesktopTest
    {
        private const string OriginalKey = "Ticksy.NachtDesktopTest.OriginalScene";
        private const string PreviewKey = "Ticksy.NachtDesktopTest.PreviewScene";

        static NachtDesktopTest()
        {
            EditorApplication.playmodeStateChanged += OnPlayModeChanged;
        }

        [MenuItem("Tools/Nacht/Start Desktop Test")]
        public static void StartTest()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                EditorUtility.DisplayDialog("Desktop test", "Stop Play mode before starting a new test.", "OK");
                return;
            }
            if (SceneManager.sceneCount != 1)
            {
                EditorUtility.DisplayDialog("Desktop test", "Open only your Nacht map scene before starting this test.", "OK");
                return;
            }
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            Scene source = SceneManager.GetActiveScene();
            if (string.IsNullOrEmpty(source.path) || source.isDirty)
            {
                EditorUtility.DisplayDialog("Desktop test", "Save your Nacht map scene first, then start the test again.", "OK");
                return;
            }

            GameObject[] roots = source.GetRootGameObjects();
            int count = 0;
            foreach (GameObject root in roots)
                if (root.activeSelf && root.name.StartsWith("Nacht_", StringComparison.Ordinal)) count++;
            if (count == 0)
            {
                EditorUtility.DisplayDialog("Desktop test", "No active building objects beginning with Nacht_ were found in this scene.", "OK");
                return;
            }

            string originalPath = source.path;
            string previewPath = AssetDatabase.GenerateUniqueAssetPath("Assets/NachtDesktopTestPreview.unity");
            Scene preview = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Additive);
            try
            {
                SceneManager.SetActiveScene(preview);
                foreach (GameObject root in roots)
                {
                    if (!root.activeSelf || !root.name.StartsWith("Nacht_", StringComparison.Ordinal)) continue;
                    GameObject clone = UnityEngine.Object.Instantiate(root);
                    clone.name = root.name;
                    SceneManager.MoveGameObjectToScene(clone, preview);
                    // Keep only geometry and physics. No H3VR gameplay scripts run in the test.
                    foreach (MonoBehaviour behaviour in clone.GetComponentsInChildren<MonoBehaviour>(true))
                        if (behaviour != null) UnityEngine.Object.DestroyImmediate(behaviour);
                }

                RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
                RenderSettings.ambientLight = new Color(0.6f, 0.6f, 0.6f);
                GameObject sun = new GameObject("Desktop test light");
                Light light = sun.AddComponent<Light>();
                light.type = LightType.Directional;
                light.intensity = 0.8f;
                sun.transform.rotation = Quaternion.Euler(50f, -30f, 0f);

                GameObject player = new GameObject("Desktop test player");
                player.transform.position = new Vector3(-4f, 0.1f, -4f);
                player.AddComponent<CharacterController>();
                player.AddComponent<Ticksy.NachtTesting.NachtDesktopWalker>();
                if (!EditorSceneManager.SaveScene(preview, previewPath))
                    throw new Exception("Could not save the temporary preview scene.");

                EditorPrefs.SetString(OriginalKey, originalPath);
                EditorPrefs.SetString(PreviewKey, previewPath);
                EditorSceneManager.OpenScene(previewPath, OpenSceneMode.Single);
                EditorApplication.isPlaying = true;
                EditorApplication.ExecuteMenuItem("Window/Game");
            }
            catch (Exception exception)
            {
                if (preview.IsValid() && preview.isLoaded) EditorSceneManager.CloseScene(preview, true);
                if (!string.IsNullOrEmpty(originalPath)) EditorSceneManager.OpenScene(originalPath, OpenSceneMode.Single);
                if (!string.IsNullOrEmpty(previewPath)) AssetDatabase.DeleteAsset(previewPath);
                EditorPrefs.DeleteKey(OriginalKey);
                EditorPrefs.DeleteKey(PreviewKey);
                Debug.LogException(exception);
            }
        }

        private static void OnPlayModeChanged()
        {
            if (!EditorApplication.isPlaying && !EditorApplication.isPlayingOrWillChangePlaymode &&
                EditorPrefs.HasKey(OriginalKey))
                EditorApplication.delayCall += RestoreMap;
        }

        [MenuItem("Tools/Nacht/Return to Map")]
        public static void ReturnToMap()
        {
            if (EditorApplication.isPlaying)
                EditorApplication.isPlaying = false;
            else
                RestoreMap();
        }

        private static void RestoreMap()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;
            string original = EditorPrefs.GetString(OriginalKey, "");
            string preview = EditorPrefs.GetString(PreviewKey, "");
            if (string.IsNullOrEmpty(original)) return;
            EditorSceneManager.OpenScene(original, OpenSceneMode.Single);
            if (!string.IsNullOrEmpty(preview)) AssetDatabase.DeleteAsset(preview);
            EditorPrefs.DeleteKey(OriginalKey);
            EditorPrefs.DeleteKey(PreviewKey);
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }
}
