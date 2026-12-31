using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using MZXFake.Gameplay;

namespace MZXFake.Combat
{
    public sealed class GemBarrier : MonoBehaviour
    {
        private sealed class Entry{public int gem;public float amount,expires;}
        private readonly List<Entry> entries=new List<Entry>();
        public float Amount=>entries.Sum(e=>e.amount);
        public void Add(int gem,float amount,float duration,GemCast cast=null)
        {
            var owner=GetComponent<CombatEntity>();if(!owner.IsAlive || amount<=0)return;
            var e=entries.FirstOrDefault(x=>x.gem==gem);
            if(e==null){e=new Entry{gem=gem};entries.Add(e);}e.amount+=amount;e.expires=Time.time+duration;
            owner.NotifyShield(amount,cast);
        }
        public float Absorb(float amount,float multiplier)
        {
            multiplier=Mathf.Max(.0001f,multiplier);
            foreach(var e in entries.ToArray())
            {float blocked=Mathf.Min(e.amount,amount*multiplier);e.amount-=blocked;amount-=blocked/multiplier;if(e.amount<.001f)entries.Remove(e);if(amount<=0)break;}
            return amount;
        }
        public void Remove(int gem){entries.RemoveAll(e=>e.gem==gem);}
        public void Clear(){entries.Clear();}
        private void Update(){entries.RemoveAll(e=>Time.time>=e.expires);}
        private void OnDisable(){Clear();}
    }
}
