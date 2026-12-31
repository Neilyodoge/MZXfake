using System;
using System.Linq;
using UnityEngine;
namespace MZXFake.Gameplay
{
    [Serializable] public sealed class SnowNumber {public string name;public float value;}
    [Serializable] public sealed class SnowVisual {public string name;public GameObject prefab;}
    [Serializable] public sealed class SnowClip {public string name;public AnimationClip clip;public Vector2 trim;public float duration,speed;}
    [Serializable] public sealed class SnowShape
    {
        public string path;public int shape;public float radius;public Vector2 size,offset;public Vector2[] points;
        public bool Contains(Vector3 point,Vector3 origin,Quaternion rotation,float entityRadius)
        {
            Vector3 local=Quaternion.Inverse(rotation)*(point-origin);Vector2 p=new Vector2(local.x,local.z)-offset;
            if(shape==0)return p.magnitude<=radius+entityRadius;
            if(shape==1)return Mathf.Abs(p.x)<=size.x*.5f+entityRadius && Mathf.Abs(p.y)<=size.y*.5f+entityRadius;
            if(points==null || points.Length<3)return false;
            bool inside=false;for(int i=0,j=points.Length-1;i<points.Length;j=i++)
            {var a=points[i];var b=points[j];if((a.y>p.y)!=(b.y>p.y) && p.x<(b.x-a.x)*(p.y-a.y)/(b.y-a.y)+a.x)inside=!inside;}
            return inside;
        }
    }
    [Serializable] public sealed class SnowAttack
    {
        public string id;public float cooldown,windup,delay,range,damageFactor;public bool cold;
        public SnowNumber[] numbers;public SnowVisual[] effects;public SnowClip[] clips;public SnowClip animation;public SnowShape[] shapes;
        public float Value(string name,float fallback=0)=>numbers.FirstOrDefault(n=>n.name==name)?.value??fallback;
        public GameObject Effect(params string[] names){foreach(string name in names){var e=effects.FirstOrDefault(f=>f.name==name);if(e?.prefab!=null)return e.prefab;}return null;}
        public SnowClip Clip(params string[] names){foreach(string name in names){var c=clips.FirstOrDefault(f=>f.name==name);if(c?.clip!=null)return c;}return animation;}
    }
    [Serializable] public sealed class SnowPoolEntry {public string id;public float chance;public bool conditional;public Vector2 health;}
    [Serializable] public sealed class SnowMonsterPool {public string id;public SnowPoolEntry[] pool;}
    public sealed class SnowCombatCatalog : ScriptableObject
    {
        public SnowAttack[] attacks;public SnowMonsterPool[] monsters;
        public SnowAttack Find(string id)=>attacks.FirstOrDefault(a=>a.id==id);
        public SnowAttack Ability(string monster,string suffix)=>Find("At_"+monster+"_"+suffix);
    }
}
