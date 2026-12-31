using System;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using MZXFake.Gameplay;

namespace MZXFake.Editor
{
    public static class OriginalWorldRewardSetup
    {
        private const string Art="Assets/OriginalArt/",Output="Assets/MZX/Generated/Gameplay/";
        [Serializable] private sealed class ShrineSchema
        {public string source,availableEffect,unavailableEffect,lockedEffect,unlockEffect,useEffect;public bool gem;}
        [Serializable] private sealed class ModelSchema
        {public string source,iconQuad,fxPrepare,fxAppear,fxLoop;public bool gem;public float prepareDuration;}
        [Serializable] private sealed class Schema {public ShrineSchema[] shrines;public ModelSchema[] models;}
        private static GameObject Copy(string path,string name)
        {
            var source=AssetDatabase.LoadAssetAtPath<GameObject>(Art+path);if(source==null)throw new Exception("Missing original art "+path);
            var copy=UnityEngine.Object.Instantiate(source);copy.name=name;copy.SetActive(false);
            // Only new, purely visual copies discard unavailable original gameplay scripts.
            foreach(var t in copy.GetComponentsInChildren<Transform>(true))GameObjectUtility.RemoveMonoBehavioursWithMissingScript(t.gameObject);
            foreach(var collider in copy.GetComponentsInChildren<Collider>(true))collider.enabled=false;
            return copy;
        }
        private static GameObject Child(GameObject copy,string path)
        {var child=copy.transform.Find(path);if(child==null)throw new Exception("Missing original child "+copy.name+"/"+path);return child.gameObject;}
        private static void AdaptMaterials(GameObject copy,MeshRenderer icon=null)
        {
            // New copies translate original texture/blend fields to URP14. Source materials remain untouched.
            foreach(var renderer in copy.GetComponentsInChildren<Renderer>(true))
            {
                var materials=renderer.sharedMaterials;
                for(int i=0;i<materials.Length;i++)
                {
                    var source=materials[i];if(source==null || source.shader.name.Contains("_Lit"))continue;
                    string path=Output+"LootMat_"+AssetDatabase.AssetPathToGUID(AssetDatabase.GetAssetPath(source))+(renderer==icon?"_Icon":"")+".mat";
                    var mat=AssetDatabase.LoadAssetAtPath<Material>(path);
                    if(mat==null){mat=new Material(source);AssetDatabase.CreateAsset(mat,path);}
                    else EditorUtility.CopySerialized(source,mat);
                    Texture texture=null;
                    foreach(var key in new[]{"_MainTex","_BaseMap","_FBMainMask","_MainMask","Texture2D_F593E37E"})
                        if(source.HasProperty(key) && source.GetTexture(key)!=null){texture=source.GetTexture(key);break;}
                    if(renderer==icon)mat.shader=Shader.Find("Universal Render Pipeline/Unlit");
                    if(texture!=null && mat.HasProperty("_BaseMap"))mat.SetTexture("_BaseMap",texture);
                    if(source.HasProperty("_MainTexTiling") && mat.HasProperty("_BaseMap"))
                    {var tiling=source.GetVector("_MainTexTiling");mat.SetTextureScale("_BaseMap",new Vector2(tiling.x,tiling.y));}
                    if(mat.HasProperty("_BaseColor"))mat.SetColor("_BaseColor",source.HasProperty("_Color")?source.GetColor("_Color"):Color.white);
                    bool add=source.shader.name.Contains("_Add") || source.shader.name.Contains("DissolveParticle");
                    mat.SetFloat("_Surface",1);mat.SetFloat("_Blend",add?2:0);mat.SetFloat("_SrcBlend",(float)UnityEngine.Rendering.BlendMode.SrcAlpha);
                    mat.SetFloat("_DstBlend",(float)(add?UnityEngine.Rendering.BlendMode.One:UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha));
                    mat.SetFloat("_ZWrite",0);mat.SetFloat("_Cull",0);mat.renderQueue=3000;mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
                    mat.DisableKeyword("_ALPHAPREMULTIPLY_ON");mat.DisableKeyword("_ALPHAMODULATE_ON");
                    materials[i]=mat;EditorUtility.SetDirty(mat);
                }
                renderer.sharedMaterials=materials;
            }
        }
        private static void TintCommon(OriginalLootVisual model)
        {
            var tint=new Color(76f/85f,.9411765f,.9490196f);
            foreach(var root in new[]{model.prepare,model.appear,model.loop})
            {
                foreach(var p in root.GetComponentsInChildren<ParticleSystem>(true)){var main=p.main;var color=main.startColor;color.color*=tint;main.startColor=color;}
                foreach(var light in root.GetComponentsInChildren<Light>(true))light.color*=tint;
            }
        }
        public static string Connect()
        {
            var flow=UnityEngine.Object.FindObjectOfType<GameplayFlow>();if(flow==null)throw new Exception("Open WorldPrototype first");
            var schema=JsonUtility.FromJson<Schema>(File.ReadAllText("Research/world-loot-schema.json"));
            var catalog=AssetDatabase.LoadAssetAtPath<WorldRewardCatalog>(Output+"WorldRewardCatalog.asset");
            if(catalog==null){catalog=ScriptableObject.CreateInstance<WorldRewardCatalog>();AssetDatabase.CreateAsset(catalog,Output+"WorldRewardCatalog.asset");}
            foreach(var s in schema.shrines)
            {
                var copy=Copy(s.source,s.gem?"OriginalGemShrine":"OriginalMemoryShrine");var v=copy.AddComponent<OriginalShrineVisual>();
                v.available=Child(copy,s.availableEffect);v.unavailable=Child(copy,s.unavailableEffect);v.locked=Child(copy,s.lockedEffect);v.unlockEffect=Child(copy,s.unlockEffect);v.useEffect=Child(copy,s.useEffect);
                AdaptMaterials(copy);
                foreach(Transform child in copy.transform)child.gameObject.SetActive(false);v.available.SetActive(true);copy.SetActive(true);
                var saved=PrefabUtility.SaveAsPrefabAsset(copy,Output+copy.name+".prefab").GetComponent<OriginalShrineVisual>();
                if(s.gem)catalog.gemShrine=saved;else catalog.memoryShrine=saved;UnityEngine.Object.DestroyImmediate(copy);
            }
            foreach(var s in schema.models)
            {
                var copy=Copy(s.source,s.gem?"OriginalGemWorldModel":"OriginalMemoryWorldModel");var v=copy.AddComponent<OriginalLootVisual>();
                v.iconQuad=Child(copy,s.iconQuad).GetComponent<MeshRenderer>();v.prepare=Child(copy,s.fxPrepare);v.appear=Child(copy,s.fxAppear);v.loop=Child(copy,s.fxLoop);v.prepareDuration=s.prepareDuration;
                AdaptMaterials(copy,v.iconQuad);TintCommon(v);
                foreach(Transform child in copy.transform)child.gameObject.SetActive(false);copy.SetActive(true);
                var saved=PrefabUtility.SaveAsPrefabAsset(copy,Output+copy.name+".prefab").GetComponent<OriginalLootVisual>();
                if(s.gem)catalog.gemModel=saved;else catalog.memoryModel=saved;UnityEngine.Object.DestroyImmediate(copy);
            }
            var manager=flow.GetComponent<WorldRewardManager>()??flow.gameObject.AddComponent<WorldRewardManager>();manager.flow=flow;manager.catalog=catalog;flow.worldRewards=manager;
            var view=flow.progression.view;
            if(view.drop==null){view.drop=UnityEngine.Object.Instantiate(view.unequip,view.unequip.transform.parent);view.drop.name="DropItem";view.drop.onClick.RemoveAllListeners();}
            var dropRect=(RectTransform)view.drop.transform;dropRect.anchoredPosition=new Vector2(0,-247);
            ((RectTransform)view.unequip.transform).anchoredPosition=new Vector2(-300,-247);((RectTransform)view.sell.transform).anchoredPosition=new Vector2(300,-247);
            PrefabUtility.RecordPrefabInstancePropertyModifications(view.unequip.transform);PrefabUtility.RecordPrefabInstancePropertyModifications(view.sell.transform);
            view.drop.GetComponentInChildren<TMPro.TMP_Text>().text="放在地上";
            foreach(var c in view.drop.GetComponentsInChildren<Component>(true))if(c!=null){EditorUtility.SetDirty(c);PrefabUtility.RecordPrefabInstancePropertyModifications(c);}
            EditorUtility.SetDirty(view);PrefabUtility.RecordPrefabInstancePropertyModifications(view);
            var instructions=flow.guide.transform.Find("Generic Window/CombatInstructions")?.GetComponent<TMPro.TMP_Text>();
            if(instructions!=null)
            {instructions.text="WASD 移动 · 鼠标瞄准 · 左键射击\nQ 手炮 · R 三连射 · 空格闪避\n1 / 2 施放 W / E 槽记忆 · D 被动\n清场解锁神龛，靠近按 E 使用，出现后再按 E 拾取\n记忆优先装备空 W/E，同类已装备精粹自动合并\nK 背包 · M 地图 · E 交互 / 商店 / 推进 · C 角色\n未领取物品保留在房间，返回时仍可拾取";
                EditorUtility.SetDirty(instructions);PrefabUtility.RecordPrefabInstancePropertyModifications(instructions);}
            foreach(var asset in new UnityEngine.Object[]{manager,flow,catalog}){EditorUtility.SetDirty(asset);if(!(asset is ScriptableObject))PrefabUtility.RecordPrefabInstancePropertyModifications(asset);}
            AssetDatabase.SaveAssets();EditorSceneManager.MarkSceneDirty(flow.gameObject.scene);EditorSceneManager.SaveScene(flow.gameObject.scene);
            return "Connected original locked shrines, timed world models and persistent ground rewards";
        }
    }
}
