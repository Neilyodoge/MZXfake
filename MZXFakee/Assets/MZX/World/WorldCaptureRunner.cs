using System;
using System.IO;
using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;
using MZXFake.Combat;
using MZXFake.UI;

namespace MZXFake.World
{
    public sealed class WorldCaptureRunner : MonoBehaviour
    {
        [Serializable] private sealed class CaptureReport {public bool passed,clickTravel;public int nodeCount;public string room,error;}
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Boot()
        {
            if(!Environment.GetCommandLineArgs().Contains("--mzx-world-capture"))return;
            new GameObject("BackgroundWorldCapture").AddComponent<WorldCaptureRunner>();
        }
        private IEnumerator Start()
        {
            yield return null;yield return null;
            var report=new CaptureReport();
            var args=Environment.GetCommandLineArgs();int i=Array.IndexOf(args,"--mzx-capture-path");
            string path=i>=0 && i+1<args.Length?args[i+1]:Path.Combine(Application.dataPath,"../Research/world-capture");
            var run=FindObjectOfType<WorldRun>();run.round.player.GetComponent<CombatInput>().enabled=false;AudioListener.volume=0;
            yield return new WaitForSeconds(.2f);
            try{Capture(path+"-room.png");}catch(Exception e){report.error=e.ToString();}
            run.ShowMap(true);yield return null;yield return null;Canvas.ForceUpdateCanvases();yield return null;
            report.nodeCount=run.map.NodeCount;
            try
            {
                Capture(path+"-map.png");
                // Raycast through the real EventSystem, then send the actual button click.
                var node=run.map.nodeParent.GetComponentsInChildren<OriginalWorldNode>().First(n=>run.CanTravel(n.Index));
                Canvas.ForceUpdateCanvases();
                var pointer=new PointerEventData(EventSystem.current){position=RectTransformUtility.WorldToScreenPoint(null,node.transform.position)};
                var hits=new System.Collections.Generic.List<RaycastResult>();EventSystem.current.RaycastAll(pointer,hits);
                var hit=hits.FirstOrDefault(r=>r.gameObject!=null && r.gameObject.GetComponentInParent<OriginalWorldNode>()==node);
                if(hit.gameObject!=null)
                {
                    ExecuteEvents.ExecuteHierarchy(hit.gameObject,pointer,ExecuteEvents.pointerClickHandler);
                    report.clickTravel=run.Session.CurrentNode==node.Index;
                }
                report.room=run.CurrentRoomId;
            }
            catch(Exception e){report.error=(report.error??"")+e;}
            report.passed=report.error==null && report.clickTravel && report.nodeCount>0;
            Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(path)));File.WriteAllText(path+"-report.json",JsonUtility.ToJson(report,true));
            Time.timeScale=1;Application.Quit(report.passed?0:1);
        }
        private sealed class CanvasCaptureState
        {
            public Canvas canvas;public RenderMode mode;public Camera camera;public float plane;
            public RectTransform rect;public Vector3 position,scale;public Quaternion rotation;public Vector2 size;
            public CanvasCaptureState(Canvas value)
            {
                canvas=value;mode=value.renderMode;camera=value.worldCamera;plane=value.planeDistance;
                rect=(RectTransform)value.transform;position=rect.localPosition;rotation=rect.localRotation;scale=rect.localScale;size=rect.sizeDelta;
            }
            public void Restore()
            {
                canvas.renderMode=mode;canvas.worldCamera=camera;canvas.planeDistance=plane;
                rect.localPosition=position;rect.localRotation=rotation;rect.localScale=scale;rect.sizeDelta=size;
            }
        }
        private static void Capture(string path)
        {
            var camera=Camera.main;var hud=FindObjectOfType<OriginalCombatHud>();
            // Every independent overlay canvas must render into the same screenshot target.
            var states=FindObjectsOfType<Canvas>().Where(c=>c.isRootCanvas&&c.renderMode==RenderMode.ScreenSpaceOverlay).Select(c=>new CanvasCaptureState(c)).ToArray();
            var oldTarget=camera.targetTexture;var oldActive=RenderTexture.active;
            var target=new RenderTexture(Screen.width,Screen.height,24,RenderTextureFormat.ARGB32);target.Create();Texture2D texture=null;
            try
            {
                camera.targetTexture=target;
                foreach(var state in states){state.canvas.renderMode=RenderMode.ScreenSpaceCamera;state.canvas.worldCamera=camera;state.canvas.planeDistance=1;}
                hud.RefreshNow();foreach(var text in FindObjectsOfType<TMP_Text>())if(text.gameObject.activeInHierarchy)text.ForceMeshUpdate(true);
                Canvas.ForceUpdateCanvases();
                RenderPipeline.SubmitRenderRequest(camera,new UniversalRenderPipeline.SingleCameraRequest{destination=target});
                RenderTexture.active=target;texture=new Texture2D(Screen.width,Screen.height,TextureFormat.RGBA32,false);texture.ReadPixels(new Rect(0,0,Screen.width,Screen.height),0,0);texture.Apply();
                Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(path)));File.WriteAllBytes(path,texture.EncodeToPNG());
            }
            finally
            {
                camera.targetTexture=oldTarget;foreach(var state in states)state.Restore();
                Canvas.ForceUpdateCanvases();foreach(var state in states)LayoutRebuilder.ForceRebuildLayoutImmediate(state.rect);Canvas.ForceUpdateCanvases();RenderTexture.active=oldActive;
                if(texture!=null)Destroy(texture);target.Release();Destroy(target);
            }
        }
    }
}
