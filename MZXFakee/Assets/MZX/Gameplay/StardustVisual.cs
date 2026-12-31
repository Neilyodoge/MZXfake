using UnityEngine;
namespace MZXFake.Gameplay
{
    public sealed class StardustVisual : MonoBehaviour
    {
        public GameObject available,use;
        public Transform shake;
        public float delay=.35f;
        public int Amount {get;private set;}
        public bool Collected {get;private set;}
        public float Age {get;private set;}
        private BossRewardService owner;
        private Vector3 origin;
        private MZXFake.World.DewRandom random;
        public void Initialize(BossRewardService service,int amount,MZXFake.World.DewRandom rng)
        {owner=service;Amount=amount;random=rng;origin=shake.localPosition;shake.localRotation=Quaternion.Euler(rng.NextFloat(0,360),rng.NextFloat(0,360),rng.NextFloat(0,360));float scale=rng.NextFloat(.8f,1.2f);var offset=Vector3.up*rng.NextFloat(-.5f,.5f);available.transform.localScale*=scale;use.transform.localScale*=scale;available.transform.localPosition+=offset;use.transform.localPosition+=offset;OriginalLootVisual.Play(available);}
        private void Update(){if(owner==null || !owner.CanTick || Collected)return;Age+=Time.deltaTime;shake.localPosition=origin+random.OnUnitSphere()*.02f;}
        public bool CanCollect=>!Collected && owner!=null && owner.CanAct && Age>=delay && Vector3.Distance(owner.Player.transform.position,transform.position)<=4.25f;
        public bool Collect(){if(!CanCollect)return false;Collected=true;available.SetActive(false);OriginalLootVisual.Play(use);owner.CreditStardust(this);Destroy(gameObject,2);return true;}
        public void Discard(){Collected=true;gameObject.SetActive(false);Destroy(gameObject);}
    }
}
