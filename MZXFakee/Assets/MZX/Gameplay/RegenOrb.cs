using UnityEngine;
using MZXFake.Combat;
namespace MZXFake.Gameplay
{
    public sealed class RegenOrb : MonoBehaviour
    {
        public float expirationTime=16;
        public float ExpirationAge {get;private set;}
        public bool Attracted=>attracted;
        public OriginalPickupMotion motion;
        public GameObject mainEffect,pickupEffect;
                public bool Collected {get;private set;}
        public float Age {get;private set;}
        private BossRewardService economy;
        private Vector2 velocity;
        private float verticalVelocity;
        private bool attracted;
        public void Initialize(BossRewardService provider,MZXFake.World.DewRandom random)
        {
            economy=provider;motion=JsonUtility.FromJson<OriginalPickupMotion>(JsonUtility.ToJson(motion));
            uint seed=random.NextUInt32()^0x9e3779b9u;if(seed==0)seed=1;
            motion.maxVelocity*=Variation(ref seed);motion.velocityDeceleration*=Variation(ref seed);
            motion.velocityAccelerationMax*=Variation(ref seed);motion.velocityAccelerationMin*=Variation(ref seed);
            motion.attractionRange*=Variation(ref seed);motion.pickupRange*=Variation(ref seed);
            motion.yPosFromGround*=Variation(ref seed);motion.timeoutMagnetTime*=Variation(ref seed);motion.pickupDelay*=Variation(ref seed);
            velocity=random.InsideUnitCircle()*motion.maxInitialVelocity;OriginalLootVisual.Play(mainEffect);
        }
        private float Variation(ref uint seed)
        {seed^=seed<<13;seed^=seed>>17;seed^=seed<<5;return 1+((seed&0xffffff)/16777216f*2-1)*motion.variationStrength;}
        private void Update()
        {
            if(economy==null || Collected || !economy.CanTick || Time.deltaTime<=0)return;
            Tick(Time.deltaTime,economy.Player);
        }
        private void Tick(float dt,CombatEntity player)
        {
            Age+=dt;Vector3 delta=player!=null && player.IsAlive?player.transform.position-transform.position:Vector3.one*10000;Vector2 flat=new Vector2(delta.x,delta.z);float d=flat.magnitude;
            bool ready=Age>motion.pickupDelay && player!=null && player.IsAlive;
            if(motion.enableTimeoutMagnet && Age>motion.timeoutMagnetTime){if(ready)attracted=true;}
            else attracted=ready && (attracted || d<=motion.attractionRange);
            if(!attracted){ExpirationAge+=dt;if(ExpirationAge>expirationTime){Discard();return;}}
            if(attracted)
            {
                if(d<motion.pickupRange){Collect();return;}
                float factor=Mathf.Clamp01((d-motion.pickupRange)/Mathf.Max(.0001f,motion.attractionRange-motion.pickupRange));
                float strength=1-factor;var turned=Vector3.RotateTowards(new Vector3(velocity.x,velocity.y,0).normalized,new Vector3(flat.x,flat.y,0).normalized,dt*motion.fixDirectionMaxSpeedRad*strength,0);
                velocity=new Vector2(turned.x,turned.y)*velocity.magnitude;
                velocity=Vector2.MoveTowards(velocity,flat.normalized*motion.maxVelocity,Mathf.Lerp(motion.velocityAccelerationMin,motion.velocityAccelerationMax,factor)*dt);
                // Collect swept crossings as well, so a long frame cannot overshoot a small pickup radius.
                Vector2 step=velocity*dt;float along=step.sqrMagnitude>0?Mathf.Clamp01(Vector2.Dot(flat,step)/step.sqrMagnitude):0;
                if((flat-step*along).magnitude<motion.pickupRange){Collect();return;}
            }
            else velocity=Vector2.MoveTowards(velocity,Vector2.zero,motion.velocityDeceleration*dt);
            Vector3 pos=transform.position+new Vector3(velocity.x,verticalVelocity,velocity.y)*dt;
            if(Physics.Raycast(transform.position+Vector3.up*3,Vector3.down,out var ground,6))
            {
                float floor=ground.point.y+motion.yPosFromGround;
                if(pos.y<floor){pos.y=floor;verticalVelocity=0;}
                else if(attracted && pos.y<player.transform.position.y+motion.yPosFromGround){pos.y=Mathf.MoveTowards(pos.y,player.transform.position.y+motion.yPosFromGround,dt*motion.maxVelocity);verticalVelocity=0;}
                else verticalVelocity-=18.8f*dt;
            }
            transform.position=pos;
        }
        public bool Collect()
        {
            if(Collected || economy==null || !economy.CanAct || !attracted)return false;Collected=true;mainEffect.SetActive(false);OriginalLootVisual.Play(pickupEffect);
            economy.RegenCollected(this);Destroy(gameObject,1);return true;
        }
        public void Discard(){economy?.RegenDiscarded(this);Collected=true;gameObject.SetActive(false);Destroy(gameObject);}
    }
}
