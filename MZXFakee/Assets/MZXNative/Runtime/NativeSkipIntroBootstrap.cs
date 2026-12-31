using System;
using System.Collections;
using System.Reflection;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace MZX.Native.Runtime
{
    /// <summary>
    /// Removes startup splash slides, intro transition, and first-session title splash overlay
    /// when launching from Assets/MZXNative/Scenes/Splash.unity, while preserving all native
    /// RuntimeInitializeOnLoadMethod engine/save/resource initialization.
    /// </summary>
    public static class NativeSkipIntroBootstrap
    {
        private const string SplashSceneName = "Splash";
        private const string IntroSceneName = "Intro";
        private const string TitleSceneName = "Title";

        private static bool s_Initialized;
        private static bool s_TitleLoadScheduled;
        private static Runner s_Runner;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void OnBeforeSceneLoad()
        {
            s_Initialized = false;
            s_TitleLoadScheduled = false;
            s_Runner = null;

            ApplySkipFlags();
            EnsureInitialized();
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void OnAfterSceneLoad()
        {
            EnsureInitialized();
            ApplySkipFlags();

            Scene active = SceneManager.GetActiveScene();
            HandleScene(active);
        }

        private static void EnsureInitialized()
        {
            if (s_Initialized)
            {
                return;
            }

            s_Initialized = true;
            SceneManager.sceneLoaded -= OnSceneLoaded;
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            ApplySkipFlags();
            HandleScene(scene);
        }

        private static void HandleScene(Scene scene)
        {
            if (!scene.IsValid())
            {
                return;
            }

            if (string.Equals(scene.name, TitleSceneName, StringComparison.Ordinal))
            {
                s_TitleLoadScheduled = false;
                ApplySkipFlags();
                return;
            }

            if (string.Equals(scene.name, SplashSceneName, StringComparison.Ordinal))
            {
                SuppressSplashControllerAndSlides(scene);
                ScheduleDirectTitleLoad();
                return;
            }

            if (string.Equals(scene.name, IntroSceneName, StringComparison.Ordinal))
            {
                ScheduleDirectTitleLoad();
            }
        }

        private static void SuppressSplashControllerAndSlides(Scene scene)
        {
            GameObject[] roots = scene.GetRootGameObjects();
            for (int i = 0; i < roots.Length; i++)
            {
                GameObject root = roots[i];
                if (root == null)
                {
                    continue;
                }

                MonoBehaviour[] behaviours = root.GetComponentsInChildren<MonoBehaviour>(true);
                for (int j = 0; j < behaviours.Length; j++)
                {
                    MonoBehaviour behaviour = behaviours[j];
                    if (behaviour == null)
                    {
                        continue;
                    }

                    if (string.Equals(behaviour.GetType().Name, "Splash_SceneController", StringComparison.Ordinal))
                    {
                        behaviour.StopAllCoroutines();
                        behaviour.enabled = false;
                    }
                }

                Transform[] transforms = root.GetComponentsInChildren<Transform>(true);
                for (int j = 0; j < transforms.Length; j++)
                {
                    Transform t = transforms[j];
                    if (t != null && t.name.StartsWith("Slide -", StringComparison.Ordinal))
                    {
                        CanvasGroup cg = t.GetComponent<CanvasGroup>();
                        if (cg != null)
                        {
                            cg.alpha = 0f;
                        }

                        if (t.gameObject.activeSelf)
                        {
                            t.gameObject.SetActive(false);
                        }
                    }
                }
            }
        }

        private static void ScheduleDirectTitleLoad()
        {
            if (s_TitleLoadScheduled)
            {
                return;
            }

            s_TitleLoadScheduled = true;
            Runner runner = GetOrCreateRunner();
            runner.BeginLoadTitle();
        }

        private static Runner GetOrCreateRunner()
        {
            if (s_Runner != null)
            {
                return s_Runner;
            }

            GameObject go = new GameObject("MZXNativeSkipIntroRunner");
            go.hideFlags = HideFlags.HideAndDontSave;
            UnityEngine.Object.DontDestroyOnLoad(go);
            s_Runner = go.AddComponent<Runner>();
            return s_Runner;
        }

        private static void ApplySkipFlags()
        {
            try
            {
                Type dewSaveType = Type.GetType("DewSave, Dew.Core", false);
                if (dewSaveType != null)
                {
                    FieldInfo platformField = dewSaveType.GetField(
                        "platformSettings",
                        BindingFlags.Public | BindingFlags.Static);
                    object platformSettings = platformField != null ? platformField.GetValue(null) : null;
                    if (platformSettings != null)
                    {
                        FieldInfo gameplayField = platformSettings.GetType().GetField(
                            "gameplay",
                            BindingFlags.Public | BindingFlags.Instance);
                        object gameplay = gameplayField != null ? gameplayField.GetValue(platformSettings) : null;
                        if (gameplay != null)
                        {
                            Type gameplayType = gameplay.GetType();
                            SetBoolField(gameplayType, gameplay, "skipIntro", true);
                            SetBoolField(gameplayType, gameplay, "skipPhotosensitivityWarning", true);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.LogWarning("[MZXNativeSkipIntro] Failed to update DewSave skip flags: " + ex.Message);
            }

            try
            {
                Type titleManagerType = Type.GetType("TitleManager, Dew.Core", false);
                if (titleManagerType != null)
                {
                    FieldInfo firstSessionField = titleManagerType.GetField(
                        "IsFirstTitleScreenInThisSession",
                        BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static);
                    if (firstSessionField != null && firstSessionField.FieldType == typeof(bool))
                    {
                        firstSessionField.SetValue(null, false);
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.LogWarning("[MZXNativeSkipIntro] Failed to clear TitleManager first-session splash flag: " + ex.Message);
            }
        }

        private static void SetBoolField(Type targetType, object instance, string fieldName, bool value)
        {
            FieldInfo field = targetType.GetField(
                fieldName,
                BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
            if (field != null && field.FieldType == typeof(bool))
            {
                field.SetValue(instance, value);
            }
        }

        private sealed class Runner : MonoBehaviour
        {
            private bool _loading;

            public void BeginLoadTitle()
            {
                if (_loading)
                {
                    return;
                }

                _loading = true;
                StartCoroutine(LoadTitleNextFrame());
            }

            private IEnumerator LoadTitleNextFrame()
            {
                // Let all native AfterSceneLoad / Awake initializers finish on frame 0.
                yield return null;

                ApplySkipFlags();

                Scene active = SceneManager.GetActiveScene();
                if (!string.Equals(active.name, TitleSceneName, StringComparison.Ordinal))
                {
                    SceneManager.LoadScene(TitleSceneName, LoadSceneMode.Single);
                }

                _loading = false;
            }
        }
    }
}
