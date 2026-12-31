using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using MZXFake.Gameplay;
namespace MZXFake.Editor
{
    public static class OriginalDifficultySetup
    {
        private const string Generated="Assets/MZX/Generated/Difficulty/";
        [Serializable] private sealed class Key {public float time,value,inSlope,outSlope,inWeight,outWeight;public int weightedMode;}
        [Serializable] private sealed class Row {public string id;public Key[] predictionKeys;}
        [Serializable] private sealed class Schema {public int zonesInLoop;public DifficultyDefinition[] difficulties;}
        [Serializable] private sealed class KeySchema {public Row[] difficulties;}
        public static string Prepare()
        {
            var json=File.ReadAllText("Research/original-difficulty-schema.json");var data=JsonUtility.FromJson<Schema>(json);var keys=JsonUtility.FromJson<KeySchema>(json);
            Directory.CreateDirectory(Generated);var catalog=AssetDatabase.LoadAssetAtPath<DifficultyCatalog>(Generated+"DifficultyCatalog.asset");
            if(catalog==null){catalog=ScriptableObject.CreateInstance<DifficultyCatalog>();AssetDatabase.CreateAsset(catalog,Generated+"DifficultyCatalog.asset");}
            catalog.zonesInLoop=data.zonesInLoop;catalog.difficulties=data.difficulties;
            foreach(var d in catalog.difficulties)
            {
                d.icon=AssetDatabase.LoadAssetAtPath<Sprite>(d.iconPath);if(d.icon==null)throw new Exception("Missing original difficulty icon "+d.id);
                d.prediction=new AnimationCurve(keys.difficulties.First(r=>r.id==d.id).predictionKeys.Select(k=>new Keyframe(k.time,k.value,k.inSlope,k.outSlope,k.inWeight,k.outWeight){weightedMode=(WeightedMode)k.weightedMode}).ToArray());
            }
            EditorUtility.SetDirty(catalog);AssetDatabase.SaveAssets();
            var flow=UnityEngine.Object.FindObjectOfType<GameplayFlow>();if(flow==null)throw new Exception("Open WorldPrototype before configuring difficulty");
            // The original tooltip presenters were removed from recovered UI; their serialized child views must not remain visible.
            foreach(var button in flow.title.GetComponentsInChildren<Button>(true))
            {var tooltip=button.transform.Find("Text/Tooltip");if(tooltip!=null)tooltip.gameObject.SetActive(false);}
            var shade=flow.title.transform.Find("Big Screen Black Effect")?.GetComponent<Image>();
            if(shade!=null){shade.gameObject.SetActive(true);shade.raycastTarget=false;shade.color=new Color(.024f,.027f,.133f,.68f);shade.transform.SetAsFirstSibling();}
            var state=flow.GetComponent<RunDifficulty>()??flow.gameObject.AddComponent<RunDifficulty>();state.catalog=catalog;state.flow=flow;state.selectedId="diffNormal";flow.difficulty=state;
            var view=flow.GetComponent<OriginalDifficultyView>()??flow.gameObject.AddComponent<OriginalDifficultyView>();view.difficulty=state;
            var previous=flow.title.transform.Find("OriginalDifficultySelection");if(previous!=null)UnityEngine.Object.DestroyImmediate(previous.gameObject);
            var panel=UnityEngine.Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/OriginalDifficultyUI/OriginalDifficultyPanel.prefab"),flow.title.transform,false);panel.name="OriginalDifficultySelection";panel.SetActive(true);
            Fixed(panel.transform,new Vector2(580,560),new Vector2(510,0));
            var originalTitle=panel.GetComponentsInChildren<TMP_Text>(true).First(t=>t.name=="Difficulty Title");originalTitle.text="梦境难度";originalTitle.fontSharedMaterial=originalTitle.font.material;originalTitle.fontSize=28;originalTitle.raycastTarget=false;
            Fixed(originalTitle.transform,new Vector2(520,50),new Vector2(0,235));
            var parent=panel.GetComponentsInChildren<Transform>(true).First(t=>t.name=="Difficulty Group");Fixed(parent,new Vector2(440,80),new Vector2(0,165));
            var layout=parent.GetComponent<HorizontalLayoutGroup>();if(layout!=null){layout.enabled=true;layout.childControlHeight=layout.childControlWidth=false;layout.childForceExpandHeight=layout.childForceExpandWidth=false;layout.spacing=20;layout.childAlignment=TextAnchor.MiddleCenter;}
            view.options=catalog.difficulties.Select(d=>
            {
                var obj=UnityEngine.Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/OriginalDifficultyUI/OriginalDifficultyItem.prefab"),parent,false);obj.name=d.id;obj.SetActive(true);
                var option=obj.AddComponent<OriginalDifficultyOption>();option.id=d.id;option.view=view;option.selected=obj.transform.Find("Active Object").gameObject;
                option.icon=obj.transform.Find("UI_DifficultyIcon/Image").GetComponent<Image>();option.iconGroup=obj.transform.Find("UI_DifficultyIcon").GetComponent<CanvasGroup>()??obj.transform.Find("UI_DifficultyIcon").gameObject.AddComponent<CanvasGroup>();
                option.button=obj.GetComponentInChildren<Button>(true);option.button.interactable=true;option.button.targetGraphic.raycastTarget=true;option.icon.raycastTarget=true;option.icon.sprite=d.icon;option.icon.preserveAspect=true;
                Fixed(option.selected.transform,new Vector2(30,30),new Vector2(24,-24));
                return option;
            }).ToArray();
            view.heading=Label(originalTitle,panel.transform,"ChosenDifficulty",30,new Vector2(0,90),new Vector2(520,45));
            view.description=Label(originalTitle,panel.transform,"DifficultyDescription",21,new Vector2(0,-100),new Vector2(500,300));view.description.alignment=TextAlignmentOptions.TopLeft;
            var hud=flow.hud.transform.Find("Playing View");var old=hud.Find("OriginalRunDifficulty");if(old!=null)UnityEngine.Object.DestroyImmediate(old.gameObject);
            var hudRoot=new GameObject("OriginalRunDifficulty",typeof(RectTransform));hudRoot.transform.SetParent(hud,false);Fixed(hudRoot.transform,new Vector2(220,45),Vector2.zero);
            var hudRect=(RectTransform)hudRoot.transform;hudRect.anchorMin=hudRect.anchorMax=new Vector2(0,1);hudRect.pivot=new Vector2(0,1);hudRect.anchoredPosition=new Vector2(30,-128);
            var image=UnityEngine.Object.Instantiate(view.options[0].icon,hudRoot.transform,false);image.name="DifficultyIcon";image.raycastTarget=false;Fixed(image.transform,new Vector2(42,42),new Vector2(-85,0));view.hudIcon=image;
            view.hudName=Label(originalTitle,hudRoot.transform,"DifficultyName",22,new Vector2(25,0),new Vector2(155,42));view.hudName.alignment=TextAlignmentOptions.MidlineLeft;
            foreach(var graphic in panel.GetComponentsInChildren<Graphic>(true))if(graphic.GetComponentInParent<Button>(true)==null)graphic.raycastTarget=false;
            view.Refresh();EditorSceneManager.MarkSceneDirty(flow.gameObject.scene);EditorSceneManager.SaveScene(flow.gameObject.scene);
            return "Connected four original difficulty choices, original lobby panel/icons, frozen run settings and HUD";
        }
        private static TMP_Text Label(TMP_Text source,Transform parent,string name,int size,Vector2 pos,Vector2 dimensions)
        {var obj=new GameObject(name,typeof(RectTransform));obj.transform.SetParent(parent,false);var text=obj.AddComponent<TextMeshProUGUI>();text.font=source.font;text.fontSharedMaterial=source.font.material;text.fontSize=size;text.color=Color.white;text.alignment=TextAlignmentOptions.Center;text.raycastTarget=false;Fixed(obj.transform,dimensions,pos);return text;}
        private static void Fixed(Transform t,Vector2 size,Vector2 position)
        {
            foreach(var layout in t.GetComponents<LayoutGroup>())layout.enabled=false;
            var fit=t.GetComponent<ContentSizeFitter>();if(fit!=null)fit.enabled=false;
            var rect=(RectTransform)t;rect.anchorMin=rect.anchorMax=rect.pivot=new Vector2(.5f,.5f);rect.sizeDelta=size;rect.anchoredPosition=position;rect.localScale=Vector3.one;rect.localRotation=Quaternion.identity;
        }
        public static string Build(bool world,bool clean=false)
        {
            string scene=world?OriginalWorldSetup.ScenePath:OriginalCombatSetup.ScenePath,name=world?"WorldPrototype":"CombatPrototype";
            var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions{scenes=new[]{scene},locationPathName="Builds/"+name+"/"+name+".exe",target=BuildTarget.StandaloneWindows64,options=clean?BuildOptions.CleanBuildCache:BuildOptions.None});
            var summary=report.summary;var result=JsonUtility.ToJson(new BuildResult{utc=DateTime.UtcNow.ToString("o"),result=summary.result.ToString(),errors=summary.totalErrors,warnings=summary.totalWarnings,bytes=summary.totalSize,seconds=summary.totalTime.TotalSeconds},true);
            File.WriteAllText("Research/difficulty-"+(world?"world":"combat")+"-build-report.json",result);return result;
        }
        [Serializable] private sealed class BuildResult {public string utc,result;public int errors,warnings;public ulong bytes;public double seconds;}
    }
}
