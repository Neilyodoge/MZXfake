using System;
using UnityEngine;
using MZXFake.Combat;
namespace MZXFake.Gameplay
{
    public sealed class DirectedRewardProjectile : MonoBehaviour
    {
        public GameObject fly,hit;
        public float initialSpeed,targetSpeed,acceleration,collisionRadius,deviate;
        public bool Finished {get;private set;}
        private BossRewardService owner;
        private CombatEntity target;
        private Action arrive;
        private Vector3 start,bend;
        private float speed,distance,travelled;
        public void Initialize(BossRewardService service,CombatEntity entity,Action callback,MZXFake.World.DewRandom random)
        {
            owner=service;target=entity;arrive=callback;start=transform.position;speed=initialSpeed;
            var delta=entity.transform.position+Vector3.up-start;delta.y=0;distance=Mathf.Max(.01f,delta.magnitude);
            bend=random.InsideUnitSphere()*deviate;bend.y=Mathf.Abs(bend.y);OriginalLootVisual.Play(fly);
        }
        private void Update()
        {
            if(Finished || owner==null || !owner.CanTick)return;
            if(target==null || !target.IsAlive){Discard();return;}
            speed=Mathf.MoveTowards(speed,targetSpeed,acceleration*Time.deltaTime);travelled+=speed*Time.deltaTime;
            float t=Mathf.Clamp01(travelled/distance);var end=target.transform.position+Vector3.up;
            transform.position=Vector3.Lerp(start,end,t)+Mathf.Sin(t*Mathf.PI)*bend;
            if(t<1 && Vector3.Distance(transform.position,end)>collisionRadius)return;
            Finished=true;fly.SetActive(false);OriginalLootVisual.Play(hit);arrive?.Invoke();arrive=null;owner.ProjectileFinished(this);Destroy(gameObject,2);
        }
        public void Discard(){if(Finished)return;Finished=true;arrive=null;owner?.ProjectileFinished(this);gameObject.SetActive(false);Destroy(gameObject);}
    }
}
