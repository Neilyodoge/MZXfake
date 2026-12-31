using UnityEngine;

namespace MZXFake.Combat
{
    [DisallowMultipleComponent]
    public sealed class ElementalState : MonoBehaviour
    {
        private sealed class Entry
        {
            public int stacks;
            public float expiresAt,lastTick,amp;
            public CombatEntity source;
            public bool coldUsesVictimMultiplier;
            public GameObject effect;
            public ParticleSystem[] scaled;
            public float[] rates;
        }
        private readonly Entry fire=new Entry(),dark=new Entry(),cold=new Entry(),light=new Entry();
        private CombatEntity entity;
        public ElementalCatalog Catalog {get;private set;}
        public int FireStacks=>fire.stacks;
        public int DarkStacks=>dark.stacks;
        public int ColdStacks=>cold.stacks;
        public int LightStacks=>light.stacks;
        private float ColdStrength(float perStack)
        {
            if(cold.stacks==0 || Catalog==null || entity.crowdControlImmune)return 0;
            float victimMultiplier=cold.coldUsesVictimMultiplier?(entity.elementalKind==ElementalVictimKind.Hero?Catalog.cold.heroMultiplier:entity.elementalKind==ElementalVictimKind.Boss?Catalog.cold.bossMultiplier:1):1;
            return cold.stacks*perStack*(1+cold.amp)*victimMultiplier*(1-Mathf.Clamp01(entity.tenacity/100));
        }
        public float MovementMultiplier=>Mathf.Max(0,1-ColdStrength(Catalog?.coldSlowPerStack??35)/100);
        public float AttackMultiplier=>Mathf.Max(0,1-ColdStrength(Catalog?.coldCripplePerStack??25)/100);
        public int FireTicks {get;private set;}
        public float LastFireDamage {get;private set;}
        public int Stacks(CombatElement e)=>EntryFor(e)?.stacks??0;
        public float ExpiresAt(CombatElement e)=>EntryFor(e)?.expiresAt??0;
        private Entry EntryFor(CombatElement e)
        {switch(e){case CombatElement.Fire:return fire;case CombatElement.Dark:return dark;case CombatElement.Cold:return cold;case CombatElement.Light:return light;default:return null;}}
        private void Awake(){entity=GetComponent<CombatEntity>();}
        public void ApplyHit(CombatElement element,CombatEntity source,float procCoefficient)
        {
            if(element==CombatElement.None || entity==null || !entity.IsAlive || source==null)return;
            var catalog=source.elementalCatalog??entity.elementalCatalog;if(catalog==null)return;Catalog=catalog;
            var entry=EntryFor(element);var definition=catalog.Definition(element);if(entry==null || definition==null)return;
            bool first=entry.stacks==0;
            bool add=element!=CombatElement.Fire || first || Random.value<Mathf.Clamp01(procCoefficient);
            if(add)entry.stacks=Mathf.Min(definition.maxStacks,entry.stacks+1);
            float duration=definition.duration*(element==CombatElement.Fire && entity.elementalKind==ElementalVictimKind.Hero?.7f:1);
            entry.expiresAt=Time.time+duration;
            float amp=source.ElementAmp(element);
            if(element==CombatElement.Cold){if(first)entry.coldUsesVictimMultiplier=true;if(amp>entry.amp)entry.coldUsesVictimMultiplier=false;}
            if(first || amp>entry.amp){entry.source=source;entry.amp=amp;}
            if(first)
            {
                entry.lastTick=Time.time;
                if(definition.effect!=null)
                {
                    entry.effect=Instantiate(definition.effect,transform);entry.effect.transform.localPosition=GetComponent<CharacterController>()?.center??Vector3.up*.7f;
                    entry.effect.SetActive(true);entry.scaled=entry.effect.GetComponentsInChildren<ParticleSystem>(true);entry.rates=new float[entry.scaled.Length];
                    for(int i=0;i<entry.scaled.Length;i++){entry.rates[i]=entry.scaled[i].emission.rateOverTimeMultiplier;entry.scaled[i].gameObject.SetActive(true);entry.scaled[i].Play(false);}
                }
            }
            if((element==CombatElement.Dark || element==CombatElement.Light) && entry.scaled!=null)
                for(int i=0;i<entry.scaled.Length;i++){var emission=entry.scaled[i].emission;emission.rateOverTimeMultiplier=entry.rates[i]*entry.stacks;}
        }
        public float Amplify(CombatElement element,float amount,CombatEntity source)
        {
            if(element==CombatElement.Dark && dark.stacks>0 && Catalog!=null)
                return amount*(1+dark.stacks*(Catalog.darkAmpPerStack+(source==null?0:source.darkEffectAmp)));
            if(element==CombatElement.Light && light.stacks>0 && Catalog!=null)
                return amount*(1+light.stacks*(Catalog.lightAmpPerStack+(source==null?0:source.lightEffectAmp)));
            return amount;
        }
        private void Burn()
        {
            if(fire.stacks==0 || fire.source==null || !entity.IsAlive || Catalog==null)return;
            float multiplier=entity.elementalKind==ElementalVictimKind.Hero?Catalog.fire.heroMultiplier:entity.elementalKind==ElementalVictimKind.Boss?Catalog.fire.bossMultiplier:1;
            LastFireDamage=Catalog.fireBaseDamage*(1+Catalog.fireAddedStackDamage*(fire.stacks-1))*(1+fire.amp)*multiplier;
            FireTicks++;entity.Damage(LastFireDamage,fire.source);
        }
        public void Advance(float now)
        {
            if(entity==null || !entity.IsAlive){Clear();return;}
            if(fire.stacks>0 && Catalog!=null)
            {
                float stop=Mathf.Min(now,fire.expiresAt);
                while(fire.stacks>0 && fire.lastTick+Catalog.fireInterval<=stop+.00001f)
                {fire.lastTick+=Catalog.fireInterval;Burn();}
                if(fire.stacks>0 && now>=fire.expiresAt)
                {if(fire.expiresAt-fire.lastTick>Catalog.fireInterval*.5f)Burn();ClearEntry(fire);}
            }
            if(dark.stacks>0 && now>=dark.expiresAt)ClearEntry(dark);
            if(cold.stacks>0 && now>=cold.expiresAt)ClearEntry(cold);
            if(light.stacks>0 && now>=light.expiresAt)ClearEntry(light);
        }
        private void Update(){Advance(Time.time);}
        private static void ClearEntry(Entry entry)
        {
            entry.stacks=0;entry.source=null;entry.amp=entry.expiresAt=0;
            if(entry.effect!=null){entry.effect.SetActive(false);Destroy(entry.effect);}entry.effect=null;entry.scaled=null;entry.rates=null;
        }
        public void ClearElement(CombatElement element){var entry=EntryFor(element);if(entry!=null)ClearEntry(entry);}
        public void Clear(){ClearEntry(fire);ClearEntry(dark);ClearEntry(cold);ClearEntry(light);}
        private void OnDisable(){Clear();}
    }
}
