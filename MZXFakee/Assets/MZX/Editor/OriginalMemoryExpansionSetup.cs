using System;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using MZXFake.Gameplay;
using TMPro;

namespace MZXFake.Editor
{
    public static class OriginalMemoryExpansionSetup
    {
        private const string Art="Assets/OriginalArt/",Output="Assets/MZX/Generated/Gameplay/";
        [Serializable] private sealed class EffectRow{public string source,path,field;}
        [Serializable] private sealed class CurveKey{public float time,value,inSlope,outSlope;}
        [Serializable] private sealed class Row
        {
            public int kind;
            public string title,description,source,icon,animationPath;
            public Vector2 animationTrim;
            public float animationSpeed,cooldown,range,castRange,apFactor,damageScaling=1,shieldFactor,shieldScaling,healFactor,healScaling,duration,knockbackDistance,knockbackDuration;
            public float countBase,countPerLevel,interval,speed,startHeight,procCoefficient=1,minStartPos,maxStartPos,randomCurveMagnitude;
            public EffectRow[] effects;
            public int maxCharges=1,shape=1;
            public MZXFake.Combat.CombatElement element;
            public Vector2 boxSize,boxOffset;
            public float windup,postDelay,adFactor,targetSpeed,acceleration,collisionRadius;
            public bool collideTerrain,displaceToCenter;
            public float stunDuration,shieldDamageAmp,empoweredAmp,empowerHealAD,empowerHealScaling,attackEffectStrength;
            public float centerShiftDuration,centerRandomMagnitude,dashDistance,dashDuration,cooldownRefundRatio;
            public float startInFrontDistance,friendlyHealAP,literalDamage,summonHealAmp;
            public CurveKey[] verticalCurve,horizontalCurve;
        }
        [Serializable] private sealed class Schema{public Row[] memories;}
        private static GameObject Effect(EffectRow e,int kind)
        {
            var original=AssetDatabase.LoadAssetAtPath<GameObject>(Art+e.source);var visual=original.transform.Find(e.path);
            if(visual==null)throw new Exception("Missing original memory visual "+e.source+"/"+e.path);
            var copy=UnityEngine.Object.Instantiate(visual.gameObject);copy.transform.SetParent(null,false);copy.name="Memory"+kind+e.field;copy.transform.localPosition=Vector3.zero;copy.transform.localRotation=Quaternion.identity;
            foreach(var t in copy.GetComponentsInChildren<Transform>(true))GameObjectUtility.RemoveMonoBehavioursWithMissingScript(t.gameObject);
            foreach(var collider in copy.GetComponentsInChildren<Collider>(true))collider.enabled=false;
            typeof(OriginalWorldRewardSetup).GetMethod("AdaptMaterials",BindingFlags.Static|BindingFlags.NonPublic).Invoke(null,new object[]{copy,null});
            foreach(var renderer in copy.GetComponentsInChildren<Renderer>(true))
            {
                if(renderer is ParticleSystemRenderer particlesRenderer)particlesRenderer.enableGPUInstancing=false;
                var old=renderer.sharedMaterial;if(old==null || !old.shader.name.Contains("Particle") || !old.HasProperty("_BaseMap") || old.GetTexture("_BaseMap")==null)continue;
                string path=Output+"MemoryMask_"+AssetDatabase.AssetPathToGUID(AssetDatabase.GetAssetPath(old))+".mat";var mat=AssetDatabase.LoadAssetAtPath<Material>(path);
                if(mat==null){mat=new Material(Shader.Find("MZX/Original Elemental Mask"));AssetDatabase.CreateAsset(mat,path);}
                mat.SetTexture("_MainTex",old.GetTexture("_BaseMap"));mat.SetTextureScale("_MainTex",old.GetTextureScale("_BaseMap"));mat.SetFloat("_UseRamp",0);mat.SetColor("_Tint",old.GetColor("_BaseColor"));EditorUtility.SetDirty(mat);renderer.sharedMaterial=mat;
            }
            foreach(var p in copy.GetComponentsInChildren<ParticleSystem>(true)){p.gameObject.SetActive(true);var main=p.main;main.playOnAwake=true;p.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);}
            copy.SetActive(true);var saved=PrefabUtility.SaveAsPrefabAsset(copy,Output+copy.name+".prefab");UnityEngine.Object.DestroyImmediate(copy);return saved;
        }
        public static string Connect()
        {
            var flow=UnityEngine.Object.FindObjectOfType<GameplayFlow>();if(flow==null)throw new Exception("Open WorldPrototype");
            var schema=JsonUtility.FromJson<Schema>(File.ReadAllText("Research/memory-expansion-schema.json"));var catalog=flow.progression.catalog;
            var memories=catalog.memories.ToList();
            foreach(var row in schema.memories)
            {
                var d=new MemoryDefinition{kind=(MemoryKind)row.kind};
                foreach(var f in typeof(Row).GetFields())
                {var target=typeof(MemoryDefinition).GetField(f.Name);if(target!=null && target.FieldType==f.FieldType)target.SetValue(d,f.GetValue(row));}
                if(row.horizontalCurve!=null)d.horizontalCurve=new AnimationCurve(row.horizontalCurve.Select(k=>new Keyframe(k.time,k.value,k.inSlope,k.outSlope)).ToArray());
                if(row.verticalCurve!=null)d.verticalCurve=new AnimationCurve(row.verticalCurve.Select(k=>new Keyframe(k.time,k.value,k.inSlope,k.outSlope)).ToArray());
                d.icon=AssetDatabase.LoadAssetAtPath<Sprite>(Art+row.icon);
                if(!string.IsNullOrEmpty(row.animationPath))d.animation=AssetDatabase.LoadAssetAtPath<AnimationClip>(Art+row.animationPath);
                if(d.icon==null)throw new Exception("Missing memory icon "+row.icon);
                foreach(var effect in row.effects)typeof(MemoryDefinition).GetField(effect.field).SetValue(d,Effect(effect,row.kind));
                int index=memories.FindIndex(m=>m.kind==d.kind);if(index<0)memories.Add(d);else memories[index]=d;
            }
            catalog.memories=memories.ToArray();EditorUtility.SetDirty(catalog);
            foreach(var hud in flow.hud.GetComponentsInChildren<MZXFake.UI.OriginalSkillHud>(true))
            {
                if(hud.skillType!=1 && hud.skillType!=2 || hud.multipleCharges==null)continue;
                hud.chargesFill=hud.multipleCharges.transform.Find("Charge Fill")?.GetComponent<UnityEngine.UI.Image>();
                hud.chargesText=hud.multipleCharges.transform.Find("Charge Text")?.GetComponent<TMP_Text>();
                EditorUtility.SetDirty(hud);PrefabUtility.RecordPrefabInstancePropertyModifications(hud);
            }
            var guide=flow.guide.transform.Find("Generic Window/CombatInstructions")?.GetComponent<TMP_Text>();
            if(guide!=null){if(!guide.text.Contains("沁爽水枪"))guide.text+="\n黑色长矛：暗刺击、眩晕，强化命中回血\n敏捷斩击：沿途命中返还部分冷却\n沁爽水枪：3 次充能，敌人眩晕、友军回复并灭火";EditorUtility.SetDirty(guide);PrefabUtility.RecordPrefabInstancePropertyModifications(guide);}
            AssetDatabase.SaveAssets();EditorSceneManager.MarkSceneDirty(flow.gameObject.scene);EditorSceneManager.SaveScene(flow.gameObject.scene);
            return "Appended original DarkSpear/SwiftSlash/SparklingWaterGun memories and charged-skill HUD";
        }
    }
}
