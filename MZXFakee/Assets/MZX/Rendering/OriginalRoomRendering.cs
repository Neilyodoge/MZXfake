using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace MZXFake.Rendering
{
    public sealed class OriginalRoomRendering : MonoBehaviour
    {
        [Serializable] public sealed class EnvironmentData
        {
            public Color ambientSky, ambientEquator, ambientGround, fog;
            public float fogStartDist, fogEndDist;
        }
        [Serializable] public sealed class LightEntry { public Light light; public float intensity; public Volume volume; }
        [Serializable] public sealed class SunController
        {
            public Transform root; public Vector3 dayAngleOffset, nightAngleOffset;
            public AnimationCurve curve; public LightEntry[] lights;
        }
        [Serializable] public sealed class Property { public string name; public int type; }
        [Serializable] public sealed class MaterialAnimation
        {
            public Material day, night; public Property[] properties;
            [NonSerialized] public Material instance;
        }
        public EnvironmentData day, night;
        public bool isDayOnStart, setDayWhenSafe, fogEnabled;
        public float smoothTime;
        public AmbientMode ambientMode;
        public FogMode fogMode;
        public Material skybox;
        public SunController[] suns = Array.Empty<SunController>();
        public MaterialAnimation[] materials = Array.Empty<MaterialAnimation>();
        public GameObject[] toDay = Array.Empty<GameObject>(), toNight = Array.Empty<GameObject>();
        public float AnimatedValue { get; private set; }
        public float TargetValue { get; private set; }
        private float velocity;
        private readonly List<Material> created = new List<Material>();
        private void Awake()
        {
            TargetValue = AnimatedValue = isDayOnStart ? 0 : 1;
            var replacement = new Dictionary<Material, Material>();
            foreach (var row in materials)
            {
                if (row.day == null || row.night == null) continue;
                row.instance = new Material(row.day); created.Add(row.instance);
                replacement[row.day] = row.instance; replacement[row.night] = row.instance;
            }
            foreach (var renderer in GetComponentsInChildren<Renderer>(true))
            {
                var array = renderer.sharedMaterials; bool changed = false;
                for (int i=0; i<array.Length; i++) if (array[i]!=null && replacement.TryGetValue(array[i],out var material)) { array[i]=material; changed=true; }
                if (changed) renderer.sharedMaterials = array;
            }
            foreach (var terrain in GetComponentsInChildren<Terrain>(true))
                if (terrain.materialTemplate != null && replacement.TryGetValue(terrain.materialTemplate, out var material)) terrain.materialTemplate = material;
            if (skybox != null && replacement.TryGetValue(skybox, out var replacementSkybox)) skybox = replacementSkybox;
            Apply();
        }
        public void SetDay(bool value, bool immediately = false)
        {
            bool wasDay = Mathf.RoundToInt(TargetValue)%2 == 0;
            if (wasDay != value)
            {
                TargetValue += 1;
                foreach (var effect in value ? toDay : toNight)
                    if (effect != null) { effect.SetActive(true); foreach (var particle in effect.GetComponentsInChildren<ParticleSystem>(true)) particle.Play(true); }
            }
            if (immediately) { AnimatedValue = TargetValue; velocity = 0; Apply(); }
        }
        private void Update()
        {
            AnimatedValue = Mathf.SmoothDamp(AnimatedValue, TargetValue, ref velocity, Mathf.Max(.001f, smoothTime));
            Apply();
        }
        private void Apply()
        {
            float t = Mathf.PingPong(AnimatedValue, 1);
            if (day != null && night != null)
            {
                RenderSettings.ambientMode = ambientMode;
                RenderSettings.ambientSkyColor = Color.Lerp(day.ambientSky, night.ambientSky, t);
                RenderSettings.ambientEquatorColor = Color.Lerp(day.ambientEquator, night.ambientEquator, t);
                RenderSettings.ambientGroundColor = Color.Lerp(day.ambientGround, night.ambientGround, t);
                RenderSettings.fog = fogEnabled; RenderSettings.fogMode = fogMode;
                RenderSettings.fogColor = Color.Lerp(day.fog, night.fog, t);
                RenderSettings.fogStartDistance = Mathf.Lerp(day.fogStartDist, night.fogStartDist, t);
                RenderSettings.fogEndDistance = Mathf.Lerp(day.fogEndDist, night.fogEndDist, t);
                if (skybox != null) RenderSettings.skybox = skybox;
            }
            foreach (var sun in suns)
            {
                if (sun.root == null) continue;
                sun.root.localRotation = Quaternion.Euler(new Vector3(180*AnimatedValue,0,0)+Vector3.Lerp(sun.dayAngleOffset,sun.nightAngleOffset,t));
                foreach (var row in sun.lights)
                {
                    if (row.light == null) continue;
                    float weight = sun.curve.Evaluate(Vector3.Dot(row.light.transform.forward,Vector3.down));
                    row.light.intensity = row.intensity*weight; row.light.enabled = row.light.intensity>.0001f;
                    if (row.volume != null) row.volume.weight = weight;
                }
            }
            foreach (var row in materials)
            {
                if (row.instance == null) continue;
                foreach (var property in row.properties)
                {
                    if (!row.day.HasProperty(property.name) || !row.night.HasProperty(property.name)) continue;
                    if (property.type==0) row.instance.SetFloat(property.name,Mathf.Lerp(row.day.GetFloat(property.name),row.night.GetFloat(property.name),t));
                    else if (property.type==1) row.instance.SetColor(property.name,Color.Lerp(row.day.GetColor(property.name),row.night.GetColor(property.name),t));
                    else row.instance.SetVector(property.name,Vector4.Lerp(row.day.GetVector(property.name),row.night.GetVector(property.name),t));
                }
            }
        }
        private void OnDestroy() { foreach (var material in created) if (material != null) Destroy(material); created.Clear(); }
    }
}
