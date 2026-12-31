using System;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using MZXFake.World;
namespace MZXFake.Gameplay
{
    public sealed partial class WorldEconomy
    {
        private sealed class QueuedOrb {public bool experience;public int amount,frames;public Vector3 position;public DewRandom random;}
        private readonly List<QueuedOrb> queuedOrbs=new List<QueuedOrb>();
        private DewRandom killRandom;
        public int PendingExperience=>pickups.Where(p=>p!=null && !p.Collected && p.experience).Sum(p=>p.Amount)+queuedOrbs.Where(p=>p.experience).Sum(p=>p.amount);
        public int QueuedGold=>queuedOrbs.Where(p=>!p.experience).Sum(p=>p.amount);
        public int KillGoldDropped {get;private set;}
        public int KillExperienceDropped {get;private set;}
        public int QueuedCount=>queuedOrbs.Count;
        private void ResetMonsterDrops(){queuedOrbs.Clear();killRandom=null;KillGoldDropped=KillExperienceDropped=0;}
        private void Update()
        {
            if(!CanAct || Time.deltaTime<=0)return;
            foreach(var orb in queuedOrbs.ToArray())if(--orb.frames<=0){queuedOrbs.Remove(orb);SpawnRewardOrb(orb);}
        }
        public void DropMonsterReward(ForestMonsterKind kind,Vector3 position)
        {
            if(!flow.HasStarted || !Player.IsAlive || flow.run.IsTransitioning)return;
            if(killRandom==null)killRandom=new DewRandom(flow.run.seed^0x47ab019du);
            int gold=flow.growthCatalog.Gold(kind,killRandom),experience=flow.Level<flow.MaxLevel?flow.growthCatalog.Experience(kind,killRandom):0;
            KillGoldDropped+=gold;KillExperienceDropped+=experience;
            flow.bossRewards?.MonsterDied(kind,position);DropRewardOrbs(false,gold,position);DropRewardOrbs(true,experience,position);
        }
        public void DropRewardOrbs(bool experience,int amount,Vector3 position)
        {
            if(amount<=0)return;
            var random=new DewRandom(unchecked(flow.run.seed+(uint)flow.run.Session.CurrentNode+(uint)(pickups.Count+queuedOrbs.Count)+7613));
            int per=amount/3,remainder=amount-per*3;
            for(int i=0;i<3;i++)
            {
                int value=per+(i==0?remainder:0);if(value<=0)continue;
                var orb=new QueuedOrb{experience=experience,amount=value,frames=i,position=position,random=random};
                if(i==0)SpawnRewardOrb(orb);else queuedOrbs.Add(orb);
            }
        }
        private void SpawnRewardOrb(QueuedOrb orb)
        {
            var prefab=flow.growthCatalog.Pickup(orb.experience,orb.amount);var pickup=Instantiate(prefab,orb.position,Quaternion.identity);
            pickup.Initialize(this,orb.amount,orb.random);pickups.Add(pickup);
        }
        private void FlushQueuedOrbs()
        {
            var pending=queuedOrbs.ToArray();queuedOrbs.Clear();
            foreach(var orb in pending)if(orb.experience)flow.ReceiveExperience(orb.amount);else flow.AddGold(orb.amount);
        }
    }
}
