using System;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Sprites;
using UnityEngine.Rendering;

namespace MZXFake.Rendering
{
    [DisallowMultipleComponent]
    public sealed class OriginalUIAtlasBounds : MonoBehaviour, IMaterialModifier
    {
        public bool preserveFullTextureWrap;
        private Graphic graphic;
        private Material source, instance;
        private static float nextScan;
        private Shader sourceShader;
        private PropertyState[] sourceProperties;
        private string[] sourceKeywords;
        private int sourceRenderQueue;
        private bool sourceInstancing, sourceDoubleSided;
        private MaterialGlobalIlluminationFlags sourceGI;

        private struct PropertyState
        {
            public int id;
            public ShaderPropertyType type;
            public float scalar;
            public int integer;
            public Vector4 vector;
            public Texture texture;
            public Vector2 scale, offset;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Boot()
        {
            nextScan=0;Canvas.willRenderCanvases-=Scan;Canvas.willRenderCanvases+=Scan;Scan();
        }
        private static void Scan()
        {
            if(!Application.isPlaying||Time.realtimeSinceStartup<nextScan)return;
            nextScan=Time.realtimeSinceStartup+1;
            foreach(var canvas in FindObjectsOfType<Canvas>(true))
            foreach(var g in canvas.GetComponentsInChildren<Graphic>(true))
            {
                // The original tick component owns its rendered material.
                bool nativeTick=g.GetComponent("UI_TickedBar")!=null;
                if(!nativeTick&&g is Image&&g.material!=null&&g.material.shader.name=="UI/TickedBar"&&g.GetComponent<OriginalHealthTicks>()==null)
                    g.gameObject.AddComponent<OriginalHealthTicks>();
                if(!nativeTick&&(g is Image||g is RawImage)&&g.material!=null&&g.material.HasProperty("_MZXUISpriteRect")&&g.GetComponent<OriginalUIAtlasBounds>()==null)
                    g.gameObject.AddComponent<OriginalUIAtlasBounds>();
            }
        }
        private void OnEnable(){graphic=GetComponent<Graphic>();graphic?.SetMaterialDirty();}
        public Material GetModifiedMaterial(Material baseMaterial)
        {
            if(!isActiveAndEnabled||baseMaterial==null||!baseMaterial.HasProperty("_MZXUISpriteRect"))return baseMaterial;
            // Material modifiers are also queried by editor previews before runtime OnEnable.
            if(graphic==null)graphic=GetComponent<Graphic>();
            if(source!=baseMaterial||instance==null)
            {
                ReleaseMaterial();
                source=baseMaterial;
                instance=new Material(baseMaterial){name=baseMaterial.name+" (Original sprite bounds)",hideFlags=HideFlags.HideAndDontSave};
                CaptureSource();
            }
            Synchronize();return instance;
        }
        private void LateUpdate(){if(instance!=null&&source!=null)Synchronize();}

        private void CaptureSource()
        {
            sourceShader=source.shader;
            sourceProperties=new PropertyState[sourceShader.GetPropertyCount()];
            for(int i=0;i<sourceProperties.Length;i++)
            {
                var p=new PropertyState{id=sourceShader.GetPropertyNameId(i),type=sourceShader.GetPropertyType(i)};
                ReadProperty(ref p);sourceProperties[i]=p;
            }
            sourceKeywords=source.shaderKeywords;
            sourceRenderQueue=source.renderQueue;
            sourceInstancing=source.enableInstancing;
            sourceDoubleSided=source.doubleSidedGI;
            sourceGI=source.globalIlluminationFlags;
        }
        private void ReadProperty(ref PropertyState p)
        {
            switch(p.type)
            {
                case ShaderPropertyType.Color:p.vector=source.GetColor(p.id);break;
                case ShaderPropertyType.Vector:p.vector=source.GetVector(p.id);break;
                case ShaderPropertyType.Texture:
                    p.texture=source.GetTexture(p.id);
                    p.scale=source.GetTextureScale(p.id);p.offset=source.GetTextureOffset(p.id);break;
                case ShaderPropertyType.Int:p.integer=source.GetInteger(p.id);break;
                default:p.scalar=source.GetFloat(p.id);break;
            }
        }
        private static bool SameKeywords(string[] a,string[] b)
        {
            if(a.Length!=b.Length)return false;
            for(int i=0;i<a.Length;i++)if(a[i]!=b[i])return false;
            return true;
        }
        private void SynchronizeSourceChanges()
        {
            if(sourceShader!=source.shader)
            {
                // A new source shader is a new material definition, including its defaults.
                instance.shader=source.shader;instance.CopyPropertiesFromMaterial(source);CaptureSource();return;
            }
            for(int i=0;i<sourceProperties.Length;i++)
            {
                var previous=sourceProperties[i];var current=previous;ReadProperty(ref current);
                switch(current.type)
                {
                    case ShaderPropertyType.Color:
                        if(!current.vector.Equals(previous.vector))instance.SetColor(current.id,(Color)current.vector);break;
                    case ShaderPropertyType.Vector:
                        if(!current.vector.Equals(previous.vector))instance.SetVector(current.id,current.vector);break;
                    case ShaderPropertyType.Texture:
                        if(current.texture!=previous.texture)instance.SetTexture(current.id,current.texture);
                        if(!current.scale.Equals(previous.scale))instance.SetTextureScale(current.id,current.scale);
                        if(!current.offset.Equals(previous.offset))instance.SetTextureOffset(current.id,current.offset);break;
                    case ShaderPropertyType.Int:
                        if(current.integer!=previous.integer)instance.SetInteger(current.id,current.integer);break;
                    default:
                        if(!current.scalar.Equals(previous.scalar))instance.SetFloat(current.id,current.scalar);break;
                }
                sourceProperties[i]=current;
            }
            var keywords=source.shaderKeywords;
            if(!SameKeywords(keywords,sourceKeywords)){instance.shaderKeywords=keywords;sourceKeywords=keywords;}
            if(source.renderQueue!=sourceRenderQueue){sourceRenderQueue=source.renderQueue;instance.renderQueue=sourceRenderQueue;}
            if(source.enableInstancing!=sourceInstancing){sourceInstancing=source.enableInstancing;instance.enableInstancing=sourceInstancing;}
            if(source.doubleSidedGI!=sourceDoubleSided){sourceDoubleSided=source.doubleSidedGI;instance.doubleSidedGI=sourceDoubleSided;}
            if(source.globalIlluminationFlags!=sourceGI){sourceGI=source.globalIlluminationFlags;instance.globalIlluminationFlags=sourceGI;}
        }
        private void Synchronize()
        {
            // Native UI also writes materialForRendering. Unchanged source properties must
            // leave those final-material updates intact (special fills, fades and transitions).
            SynchronizeSourceChanges();
            if(graphic!=null)instance.SetTexture("_MainTex",graphic.mainTexture);
            Vector4 rect=new Vector4(0,0,1,1);
            if(graphic is Image image)
            {
                var sprite=image.overrideSprite!=null?image.overrideSprite:image.sprite;
                if(sprite!=null)rect=DataUtility.GetOuterUV(sprite);
            }
            else if(graphic is RawImage raw){var uv=raw.uvRect;rect=new Vector4(uv.xMin,uv.yMin,uv.xMax,uv.yMax);}
            bool fullTexture=rect==new Vector4(0,0,1,1);
            instance.SetVector("_MZXUISpriteRect",rect);instance.SetFloat("_MZXUIUseSpriteRect",preserveFullTextureWrap&&fullTexture?0:1);
        }
        private void ReleaseMaterial()
        {
            if(instance==null)return;
            if(Application.isPlaying)Destroy(instance);else DestroyImmediate(instance);
            instance=null;
        }
        private void OnDisable()
        {
            ReleaseMaterial();source=null;sourceShader=null;sourceProperties=null;sourceKeywords=null;graphic?.SetMaterialDirty();
        }
    }
}
