using System;
using System.IO;
using System.Linq;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace MZXFake.Rendering
{
    // Isolated GPU invariants for surface composition; probe textures are never game art.
    public sealed class SurfaceRenderingSmokeRunner : MonoBehaviour
    {
        [Serializable] private sealed class Check { public string name, details; public bool passed; }
        [Serializable] private sealed class Report { public bool passed; public string utc, device; public Check[] checks; public string[] runtimeErrors; }
        private readonly List<Check> checks = new List<Check>();
        private readonly List<string> errors = new List<string>();
        private readonly List<UnityEngine.Object> owned = new List<UnityEngine.Object>();
        private string output, directory;
        private bool finished;
        private Camera cameraProbe;
        private MeshRenderer surface;
        private Light sun;
        private Texture2D constantNoise;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Boot()
        {
            if (Environment.GetCommandLineArgs().Contains("--mzx-surface-render-test"))
                new GameObject("SilentSurfaceRenderingVerification").AddComponent<SurfaceRenderingSmokeRunner>();
        }
        private void Awake()
        {
            var args = Environment.GetCommandLineArgs(); int index = Array.IndexOf(args, "--mzx-report");
            output = index >= 0 ? args[index + 1] : Path.GetFullPath("Research/surface-rendering-report.json");
            directory = Path.GetDirectoryName(output); Directory.CreateDirectory(directory);
            AudioListener.volume = 0; Application.runInBackground = true;
            Application.logMessageReceived += Log;
        }
        private void Log(string message, string stack, LogType type)
        { if (type == LogType.Error || type == LogType.Exception || type == LogType.Assert) errors.Add(message + " | " + stack); }
        private void Verify(string name, bool passed, string details = "")
        { checks.Add(new Check { name = name, passed = passed, details = details }); }
        private void Finish()
        {
            if (finished) return; finished = true;
            File.WriteAllText(output, JsonUtility.ToJson(new Report { passed = checks.All(c => c.passed) && errors.Count == 0,
                utc = DateTime.UtcNow.ToString("o"), device = SystemInfo.graphicsDeviceName, checks = checks.ToArray(), runtimeErrors = errors.ToArray() }, true));
            Application.logMessageReceived -= Log;
            foreach (var item in owned) if (item != null) Destroy(item);
            Application.Quit(checks.All(c => c.passed) && errors.Count == 0 ? 0 : 1);
        }
        private IEnumerator Start()
        {
            yield return null; yield return null;
            try { Run(); } catch (Exception exception) { errors.Add(exception.ToString()); }
            Finish();
        }
        private Texture2D Solid(Color color)
        {
            var texture = new Texture2D(2, 2, TextureFormat.RGBA32, false, true);
            texture.SetPixels(Enumerable.Repeat(color, 4).ToArray()); texture.Apply();
            texture.wrapMode = TextureWrapMode.Repeat; texture.filterMode = FilterMode.Point; owned.Add(texture); return texture;
        }
        private Color[] Draw(string filename = null)
        {
            var target = new RenderTexture(256, 144, 24, RenderTextureFormat.ARGBHalf, RenderTextureReadWrite.Linear);
            target.Create(); var previous = cameraProbe.targetTexture; var active = RenderTexture.active;
            var pixels = new Texture2D(256, 144, TextureFormat.RGBAFloat, false, true);
            try
            {
                cameraProbe.targetTexture = target;
                RenderPipeline.SubmitRenderRequest(cameraProbe, new UniversalRenderPipeline.SingleCameraRequest { destination = target });
                RenderTexture.active = target; pixels.ReadPixels(new Rect(0, 0, 256, 144), 0, 0); pixels.Apply();
                if (filename != null) File.WriteAllBytes(Path.Combine(directory, filename + ".png"), pixels.EncodeToPNG());
                return pixels.GetPixels();
            }
            finally { cameraProbe.targetTexture = previous; RenderTexture.active = active; target.Release(); Destroy(target); Destroy(pixels); }
        }
        private static Color Center(Color[] pixels)
        {
            Color sum = Color.clear; int count = 0;
            for (int y = 50; y < 94; y++) for (int x = 90; x < 166; x++) { sum += pixels[y * 256 + x]; count++; }
            return sum / count;
        }
        private static double Difference(Color[] a, Color[] b)
        {
            double sum = 0; for (int i = 0; i < a.Length; i++) sum += Math.Abs(a[i].r - b[i].r) + Math.Abs(a[i].g - b[i].g) + Math.Abs(a[i].b - b[i].b);
            return sum / a.Length;
        }
        private void Layer(Material material, int index, Color color, float emissive, bool enabled = true)
        {
            string p = "_L" + index;
            material.SetColor(p + "Color0", color); material.SetColor(p + "Color1", color);
            if (material.HasProperty(p + "Enabled")) material.SetFloat(p + "Enabled", enabled ? 1 : 0);
            material.SetFloat(p + "Emissive", emissive);
            material.SetFloat(p + "ColorSteps", 4); material.SetFloat(p + "Invert", 0);
            material.SetFloat(p + "NoiseWeight", 1); material.SetFloat(p + "AngleWeight", 0); material.SetFloat(p + "AlbedoWeight", 0);
            material.SetFloat(p + "Threshold", 0); material.SetFloat(p + "Metallic", 0); material.SetFloat(p + "Smoothness", 0);
            material.SetFloat(p + "NormalScale", 0); material.SetTexture(p + "Noise", constantNoise);
            material.SetTexture(p + "MetallicSmoothnessMap", Texture2D.whiteTexture);
            material.SetVector(p + "NoiseScales", Vector4.one); material.SetTextureScale(p + "Noise", Vector2.one); material.SetTextureOffset(p + "Noise", Vector2.zero);
        }
        private void Run()
        {
            foreach (var room in FindObjectsOfType<OriginalRoomRendering>()) room.enabled = false;
            foreach (var light in FindObjectsOfType<Light>()) light.enabled = false;
            RenderSettings.ambientMode = AmbientMode.Flat; RenderSettings.ambientLight = Color.black;
            RenderSettings.ambientProbe = new SphericalHarmonicsL2(); RenderSettings.reflectionIntensity = 0; RenderSettings.fog = false;
            var cameraObject = new GameObject("SurfaceGPUCamera"); owned.Add(cameraObject); cameraProbe = cameraObject.AddComponent<Camera>();
            cameraProbe.enabled = false; cameraProbe.orthographic = true; cameraProbe.orthographicSize = 2;
            cameraProbe.transform.position = new Vector3(9000, 4, -4); cameraProbe.transform.LookAt(new Vector3(9000, 0, 0));
            cameraProbe.clearFlags = CameraClearFlags.SolidColor; cameraProbe.backgroundColor = Color.black; cameraProbe.cullingMask = 1 << 31; cameraProbe.farClipPlane = 30; cameraProbe.allowHDR = true;
            var data = cameraProbe.GetUniversalAdditionalCameraData(); data.renderPostProcessing = false; data.volumeLayerMask = 0;
            var plane = GameObject.CreatePrimitive(PrimitiveType.Plane); owned.Add(plane); plane.layer = 31; plane.transform.position = new Vector3(9000, 0, 0);
            surface = plane.GetComponent<MeshRenderer>();
            var lightObject = new GameObject("SurfaceProbeLight"); owned.Add(lightObject); sun = lightObject.AddComponent<Light>(); sun.type = LightType.Directional;
            sun.color = Color.white; sun.intensity = 1; sun.cullingMask = 1 << 31; sun.transform.rotation = Quaternion.Euler(45, 0, 0); sun.enabled = false;
            constantNoise = Solid(new Color(.5f, .5f, .5f, 1));
            var assets = Resources.Load<OriginalRenderingVerificationAssets>("MZXRenderingVerification");
            var sources = assets.materials.Where(m => m.HasProperty("_L0Color0")).GroupBy(m => m.shader).Select(g => g.First()).ToArray();
            Verify("ground and terrain shader families loaded", sources.Length == 2);
            foreach (var source in sources)
            {
                var material = new Material(source); owned.Add(material); surface.sharedMaterial = material;
                bool terrain = material.GetFloat("_MZXTerrain") > .5f; string label = terrain ? "terrain" : "ground";
                material.SetFloat("_Cull", 0); material.SetFloat("_Smoothness", 0); material.SetFloat("_Metallic", 0);
                for (int i = 0; i < 8; i++) Layer(material, i, Color.black, 0, i == 0);
                Layer(material, 0, Color.red, 1); material.SetTexture("_Control", Solid(Color.red));
                var baseline = Draw(label + "-base-emission"); Color baseColor = Center(baseline);
                Verify(label + " emissive base is visible in linear HDR", baseColor.r > .8f && baseColor.g < .002f, baseColor.ToString());
                Layer(material, 1, Color.green, 0);
                if (terrain) material.SetTexture("_Control", Solid(Color.green));
                Color covered = Center(Draw(label + "-covered-emission"));
                Verify(label + " opaque upper layer has no hidden lower emission", covered.r < .002f && covered.g < .002f, covered.ToString());
                if (terrain) material.SetTexture("_Control", Solid(new Color(.5f, .5f, 0, 0)));
                else material.SetFloat("_L1Threshold", constantNoise.GetPixel(0, 0).r);
                Color partial = Center(Draw());
                Verify(label + " partial coverage retains proportionate lower emission", partial.r > .45f && partial.r < .55f, partial.ToString());
                material.SetFloat("_L1Emissive", 1);
                if (terrain) material.SetTexture("_Control", Solid(Color.green)); else material.SetFloat("_L1Threshold", 0);
                Color upper = Center(Draw());
                Verify(label + " full upper emission replaces lower emission", upper.r < .002f && upper.g > .8f, upper.ToString());
                if (terrain)
                {
                    material.SetFloat("_L1Enabled", 0); Color disabled = Center(Draw(label + "-disabled-layer"));
                    Verify("disabled terrain layer cannot leak default or emissive color", disabled.r > .8f && disabled.g < .002f, disabled.ToString());
                    material.SetFloat("_L1Enabled", 1); material.SetTexture("_Control", Solid(new Color(.2f, .2f, 0, 0)));
                    Color normalized = Center(Draw());
                    Verify("remaining terrain coverage is normalized", normalized.r > .45f && normalized.r < .55f && normalized.g > .45f && normalized.g < .55f, normalized.ToString());
                }
                // Compare actual BRDF output: unused global defaults cannot replace per-layer roughness.
                for (int i = 0; i < 8; i++) Layer(material, i, new Color(.3f, .3f, .3f), 0, i == 0);
                material.SetTexture("_Control", Solid(Color.red)); sun.enabled = true;
                var rough = Draw(); material.SetFloat("_Smoothness", .95f); var globalSmooth = Draw();
                Verify(label + " stale global smoothness does not change layer BRDF", Difference(rough, globalSmooth) < .0001, "difference=" + Difference(rough, globalSmooth));
                material.SetFloat("_L0Smoothness", .85f); var glossy = Draw(label + "-layer-gloss");
                Verify(label + " layer smoothness changes real GPU lighting", Difference(rough, glossy) > .0005, "difference=" + Difference(rough, glossy));
                material.SetTexture("_L0MetallicSmoothnessMap", Solid(Color.clear)); var zeroMask = Draw();
                Verify(label + " layer map alpha controls smoothness", Difference(rough, zeroMask) < .001, "difference=" + Difference(rough, zeroMask));
                material.SetTexture("_L0MetallicSmoothnessMap", Texture2D.whiteTexture); material.SetFloat("_L0Metallic", 1); var metal = Draw();
                Verify(label + " layer metallic changes real GPU lighting", Difference(glossy, metal) > .0005, "difference=" + Difference(glossy, metal));
                sun.enabled = false;
                // A palette driven by a real varying texture must respond to its saved offset.
                var stripes = new Texture2D(8, 2, TextureFormat.RGBA32, false, true); owned.Add(stripes);
                stripes.SetPixels(Enumerable.Range(0, 16).Select(i => i % 8 < 4 ? Color.black : Color.white).ToArray()); stripes.Apply(); stripes.wrapMode = TextureWrapMode.Repeat; stripes.filterMode = FilterMode.Point;
                Layer(material, 0, Color.red, 1); material.SetColor("_L0Color1", Color.green); material.SetTexture("_L0Noise", stripes);
                var firstNoise = Draw(); material.SetTextureOffset("_L0Noise", new Vector2(.5f, 0)); var offsetNoise = Draw();
                Verify(label + " saved noise offset changes actual surface pattern", Difference(firstNoise, offsetNoise) > .1, "difference=" + Difference(firstNoise, offsetNoise));
                Verify(label + " output contains no NaN or Infinity", offsetNoise.All(c => !float.IsNaN(c.r + c.g + c.b) && !float.IsInfinity(c.r + c.g + c.b)));
            }
            Verify("surface verification remains muted", AudioListener.volume == 0);
        }
    }
}
