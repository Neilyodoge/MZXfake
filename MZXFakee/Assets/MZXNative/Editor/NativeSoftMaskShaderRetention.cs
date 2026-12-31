using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace MZX.Native.EditorPort
{
    // Coffee's original runtime resolves these shaders with Shader.Find. Keep the
    // four small support shaders, including font variants, in every player.
    // The AllIn1 receiver is in Resources and uses multi_compile for SOFTMASKABLE.
    public sealed class NativeSoftMaskShaderRetention : IPreprocessBuildWithReport
    {
        static readonly string[][] Required =
        {
            new[] { "Assets/MZXNative/Shader/Hidden_UI_SoftMask.shader", "Hidden/UI/SoftMask" },
            new[] { "Assets/MZXNative/Shader/Hidden_UI_Default_SoftMaskable.shader", "Hidden/UI/Default (SoftMaskable)" },
            new[] { "Assets/MZXNative/Shader/Hidden_TMP_SDF_SoftMaskable.shader", "Hidden/TextMeshPro/Distance Field (SoftMaskable)" },
            new[] { "Assets/MZXNative/Shader/Hidden_TMP_SDF_Mobile_SoftMaskable.shader", "Hidden/TextMeshPro/Mobile/Distance Field (SoftMaskable)" }
        };
        public int callbackOrder => -1000;
        public void OnPreprocessBuild(BuildReport report) => EnsureRequiredShaders();

        public static string[] EnsureRequiredShaders()
        {
            var shaders = Required.Select(pair =>
            {
                var shader = AssetDatabase.LoadAssetAtPath<Shader>(pair[0]);
                if (shader == null || shader.name != pair[1])
                    throw new BuildFailedException("Original SoftMask support shader is missing or renamed: " + pair[0]);
                var errors = ShaderUtil.GetShaderMessages(shader).Where(m => m.severity.ToString() == "Error").Select(m => m.message).ToArray();
                if (errors.Length > 0) throw new BuildFailedException(pair[1] + ": " + string.Join("; ", errors));
                return shader;
            }).ToArray();

            var settings = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/GraphicsSettings.asset").First();
            var serialized = new SerializedObject(settings);
            var included = serialized.FindProperty("m_AlwaysIncludedShaders");
            var added = new List<string>();
            foreach (var shader in shaders)
            {
                bool exists = false;
                for (int i = 0; i < included.arraySize; i++)
                    exists |= included.GetArrayElementAtIndex(i).objectReferenceValue == shader;
                if (exists) continue;
                included.InsertArrayElementAtIndex(included.arraySize);
                included.GetArrayElementAtIndex(included.arraySize - 1).objectReferenceValue = shader;
                added.Add(shader.name);
            }
            if (added.Count > 0)
            {
                serialized.ApplyModifiedPropertiesWithoutUndo();
                EditorUtility.SetDirty(settings);
                AssetDatabase.SaveAssets();
            }
            return added.ToArray();
        }
    }
}
