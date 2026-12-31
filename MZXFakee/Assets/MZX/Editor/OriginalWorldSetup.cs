using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;
using MZXFake.World;
using MZXFake.Combat;
using MZXFake.UI;

namespace MZXFake.Editor
{
    public static class OriginalWorldSetup
    {
        [Serializable] private sealed class RoomSchema { public string id,scene;public string[] heroSpawnPaths;public float[] cameraAngles; }
        [Serializable] private sealed class Schema { public RoomSchema[] rooms; }
        private const string Art="Assets/OriginalArt/";
        public const string ScenePath="Assets/MZX/Scenes/WorldPrototype.unity";
        private const string CatalogPath="Assets/MZX/Generated/ForestRoomCatalog.asset";
        private static Schema Load()=>JsonUtility.FromJson<Schema>(File.ReadAllText("Research/forest-room-schema.json"));

        public static string PrepareRoom(int index)
        {
            var schema=Load().rooms[index];
            Directory.CreateDirectory("Assets/MZX/Generated/Rooms");
            var previous=SceneManager.GetActiveScene();
            var scene=EditorSceneManager.OpenScene(Art+schema.scene,OpenSceneMode.Additive);
            GameObject environment=null;
            try
            {
                SceneManager.SetActiveScene(previous);
                environment=new GameObject(schema.id+"_Environment");
                foreach(var original in scene.GetRootGameObjects())
                {
                    var copy=UnityEngine.Object.Instantiate(original);copy.name=original.name;
                    copy.transform.SetParent(environment.transform,true);
                    foreach(var t in copy.GetComponentsInChildren<Transform>(true))
                    {GameObjectUtility.RemoveMonoBehavioursWithMissingScript(t.gameObject);t.gameObject.layer=0;}
                    foreach(var camera in copy.GetComponentsInChildren<Camera>(true))UnityEngine.Object.DestroyImmediate(camera);
                    foreach(var listener in copy.GetComponentsInChildren<AudioListener>(true))UnityEngine.Object.DestroyImmediate(listener);
                    foreach(var terrain in copy.GetComponentsInChildren<Terrain>(true))terrain.drawInstanced=false;
                    foreach(var r in copy.GetComponentsInChildren<Renderer>(true))
                        if(r.sharedMaterial!=null && r.sharedMaterial.shader!=null && r.sharedMaterial.shader.name.Contains("volumetric"))r.enabled=false;
                    if(copy.name.Contains("Map Fake Camera") || copy.name.Contains("Map_Rift_RoomExit"))copy.SetActive(false);
                }
                var marker=environment.transform.Find(schema.heroSpawnPaths[0]);
                if(marker==null)throw new Exception("Original spawn marker missing: "+schema.id+"/"+schema.heroSpawnPaths[0]);
                var spawn=marker.position+Vector3.up*.08f;
                var rotation=marker.rotation;
                string path="Assets/MZX/Generated/Rooms/"+schema.id+".prefab";
                var prefab=PrefabUtility.SaveAsPrefabAsset(environment,path);
                var catalog=AssetDatabase.LoadAssetAtPath<OriginalRoomCatalog>(CatalogPath);
                if(catalog==null){catalog=ScriptableObject.CreateInstance<OriginalRoomCatalog>();catalog.rooms=new OriginalRoomArt[Load().rooms.Length];AssetDatabase.CreateAsset(catalog,CatalogPath);}
                catalog.rooms[index]=new OriginalRoomArt{id=schema.id,environment=prefab,heroSpawn=spawn,heroRotation=rotation,cameraAngles=schema.cameraAngles};
                EditorUtility.SetDirty(catalog);AssetDatabase.SaveAssets();
                return schema.id+"; original spawn="+spawn;
            }
            finally
            {
                if(environment!=null)UnityEngine.Object.DestroyImmediate(environment);
                EditorSceneManager.CloseScene(scene,true);SceneManager.SetActiveScene(previous);
            }
        }

        public static string AssembleScene()
        {
            var active=SceneManager.GetActiveScene();
            if(active.path!=OriginalCombatSetup.ScenePath)throw new Exception("Open the saved combat scene before assembling world.");
            if(active.isDirty)throw new Exception("Combat scene has unsaved changes.");
            EditorSceneManager.SaveScene(active,ScenePath,true);
            var world=EditorSceneManager.OpenScene(ScenePath,OpenSceneMode.Single);
            var round=UnityEngine.Object.FindObjectOfType<PrototypeRound>();
            var hud=UnityEngine.Object.FindObjectOfType<OriginalCombatHud>();
            var keep=new[]{round.gameObject,round.player.gameObject,hud.gameObject,Camera.main.gameObject};
            foreach(var root in world.GetRootGameObjects())
            {
                if(keep.Contains(root) || round.enemies.Any(e=>e.gameObject==root) || root.GetComponent<UnityEngine.EventSystems.EventSystem>()!=null)continue;
                UnityEngine.Object.DestroyImmediate(root);
            }
            foreach(var enemy in round.enemies)enemy.gameObject.SetActive(false);
            var run=round.gameObject.AddComponent<WorldRun>();run.round=round;run.catalog=AssetDatabase.LoadAssetAtPath<OriginalRoomCatalog>(CatalogPath);round.worldRun=run;
            var prefab=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/OriginalWorldUI/OriginalWorldMap.prefab");
            var map=(GameObject)PrefabUtility.InstantiatePrefab(prefab);map.transform.SetParent(hud.transform,false);
            map.name="OriginalWorldMap";run.map=map.GetComponent<OriginalWorldMap>();run.map.run=run;
            var rect=(RectTransform)map.transform;rect.anchorMin=Vector2.zero;rect.anchorMax=Vector2.one;rect.offsetMin=rect.offsetMax=Vector2.zero;rect.localScale=Vector3.one;
            foreach(var group in map.GetComponentsInChildren<CanvasGroup>(true)){group.alpha=1;group.interactable=true;group.blocksRaycasts=true;}
            foreach(var canvas in map.GetComponentsInChildren<Canvas>(true)){canvas.enabled=true;canvas.overrideSorting=false;}
            foreach(var graphic in map.GetComponentsInChildren<Graphic>(true))graphic.raycastTarget=graphic.GetComponent<Button>()!=null;
            var parent=(RectTransform)run.map.nodeParent;
            for(int i=parent.childCount-1;i>=0;i--)UnityEngine.Object.DestroyImmediate(parent.GetChild(i).gameObject);
            // Reuse an original text element for the current room and implementation status.
            var template=hud.resultSubtitle;
            var label=UnityEngine.Object.Instantiate(template,hud.transform);label.name="WorldRoomStatus";label.gameObject.SetActive(true);label.text="";label.fontSize=22;label.alignment=TextAlignmentOptions.TopLeft;
            label.raycastTarget=false;label.enableWordWrapping=true;
            var labelRect=label.rectTransform;labelRect.anchorMin=labelRect.anchorMax=new Vector2(0,1);labelRect.pivot=new Vector2(0,1);labelRect.anchoredPosition=new Vector2(24,-24);labelRect.sizeDelta=new Vector2(1050,90);labelRect.localScale=Vector3.one;
            run.statusText=label;
            map.SetActive(false);
            EditorSceneManager.MarkSceneDirty(world);EditorSceneManager.SaveScene(world);
            AssetDatabase.SaveAssets();
            return "Saved original forest world scene: "+run.catalog.rooms.Length+" rooms; map bound="+(run.map.nodePrefab!=null && run.map.edgePrefab!=null && run.map.nodeParent!=null);
        }
    }
}
