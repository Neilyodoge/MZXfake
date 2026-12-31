using System;
using System.Linq;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using MZXFake.World;
using MZXFake.Combat;
namespace MZXFake.Gameplay
{
    public sealed partial class GameplaySmokeRunner
    {
        private void EconomyTravel(int destination)
        {
            int start=run.Session.CurrentNode;var path=new Dictionary<int,int>{{start,-1}};var queue=new Queue<int>();queue.Enqueue(start);
            while(queue.Count>0 && !path.ContainsKey(destination))
            {int from=queue.Dequeue();for(int i=0;i<run.Session.Layout.nodes.Length;i++)if(!path.ContainsKey(i) && run.Session.Layout.Connected(from,i)){path[i]=from;queue.Enqueue(i);}}
            var route=new List<int>();for(int node=destination;node!=start;node=path[node])route.Add(node);route.Reverse();
            foreach(int node in route){run.Session.ClearCurrent();if(!run.Travel(node))throw new Exception("Economy traversal failed: "+run.LastError);run.ShowMap(false);run.flow.Show(GameplayWindow.None);run.round.player.GetComponent<CombatInput>().enabled=false;}
        }
        private void EconomyCamera(Vector3 point)
        {run.round.player.Relocate(point+Vector3.back*3+Vector3.up*.08f,Quaternion.identity);Camera.main.GetComponent<PrototypeCamera>().ResetFollow();}
        private IEnumerator VerifyEconomy()
        {
            var flow=run.flow;var economy=flow.economy;var player=run.round.player;var p=flow.progression;
            flow.Begin();run.ShowMap(false);player.GetComponent<CombatInput>().enabled=false;player.invulnerableUntil=999999;yield return null;
            Verify("original exploration catalog is connected",economy!=null && economy.catalog.well!=null && economy.catalog.goldStone!=null && economy.catalog.dustStone!=null && economy.catalog.dust!=null);
            Verify("start contains original gold and dust stones",economy.Stones.Count()==2 && economy.Stones.Any(s=>s.gold) && economy.Stones.Any(s=>!s.gold));
            Verify("original gold stone health and amount",economy.catalog.goldStone.GetComponent<CombatEntity>().maxHealth==2 && economy.catalog.goldStone.amount==10);
            Verify("original dust stone health and amount",economy.catalog.dustStone.GetComponent<CombatEntity>().maxHealth==3 && economy.catalog.dustStone.amount==16);
            var candidates=Enumerable.Range(0,run.Session.Layout.nodes.Length).Where(i=>run.Session.Layout.nodes[i].type==WorldNodeType.Combat && i!=run.Session.Layout.hunterStartNode).ToArray();
            int wells=economy.WellNodes.Count();Verify("well ratio rounds original eligible node count",wells>=Mathf.FloorToInt(.2f*candidates.Length) && wells<=Mathf.CeilToInt(.2f*candidates.Length));
            Verify("well excludes start merchant boss and hunter start",economy.WellNodes.All(i=>candidates.Contains(i)));Verify("well count has no duplicate nodes",wells==economy.WellNodes.Distinct().Count());
            Verify("original well map icon is included",economy.catalog.wellMapIcon!=null);
            foreach(var stone in economy.Stones)
            {Verify("resource stone is on navigation "+stone.name,UnityEngine.AI.NavMesh.SamplePosition(stone.transform.position,out var floor,.5f,UnityEngine.AI.NavMesh.AllAreas));Verify("resource only contains generated runtime scripts "+stone.name,!stone.GetComponentsInChildren<Transform>(true).Any(t=>t.GetComponents<MonoBehaviour>().Any(b=>b==null)));}
            var goldStone=economy.Stones.First(s=>s.gold);var goldEntity=goldStone.GetComponent<CombatEntity>();var goldPosition=goldStone.transform.position;EconomyCamera(goldPosition);yield return null;Capture("economy-stones");
            int beforeAttacks=p.Combat.BasicAttackCount;float attackDeadline=Time.realtimeSinceStartup+5;
            p.Combat.Submit(new CombatCommand{attack=true,aimPoint=goldPosition});
            while(p.Combat.BasicAttackCount==beforeAttacks && Time.realtimeSinceStartup<attackDeadline)yield return null;
            p.Combat.Submit(default);
            while(goldEntity.Health==2 && Time.realtimeSinceStartup<attackDeadline)yield return null;
            Verify("real basic attack projectile hits gold stone",goldEntity.Health==1,"shots="+(p.Combat.BasicAttackCount-beforeAttacks)+" health="+goldEntity.Health+" player="+player.transform.position+" stone="+goldPosition+" muzzle="+p.Combat.muzzle.position);
            if(goldEntity.Health!=1){Finish();yield break;}yield return new WaitForSeconds(.001f);
            var damageTarget=economy.Stones.First(s=>!s.gold).GetComponent<CombatEntity>();damageTarget.Damage(9999,player);Verify("resource takes one damage per hit",damageTarget.Health==2);damageTarget.Damage(9999,player);Verify("resource iframe rejects same frame multihit",damageTarget.Health==2);
            flow.Show(GameplayWindow.Pause);yield return new WaitForSecondsRealtime(.05f);goldEntity.Damage(9999,player);Verify("paused resource hits are rejected",goldEntity.Health==1);flow.Show(GameplayWindow.None);player.GetComponent<CombatInput>().enabled=false;yield return new WaitForSeconds(.01f);
            int goldBefore=flow.Gold;goldEntity.Damage(9999,player);Verify("second gold hit destroys original two health stone",!goldEntity.IsAlive);Verify("gold stone releases original amount as pickups",economy.PendingGold==10 && flow.Gold==goldBefore);
            var goldPickup=FindObjectsOfType<CurrencyPickup>().First(x=>x.gold && !x.Collected);float age=goldPickup.Age;flow.Show(GameplayWindow.Pause);yield return new WaitForSecondsRealtime(.08f);Verify("paused gold pickup clock and wallet freeze",Mathf.Approximately(goldPickup.Age,age) && flow.Gold==goldBefore);flow.Show(GameplayWindow.None);player.GetComponent<CombatInput>().enabled=false;
            player.Relocate(goldPosition+Vector3.up*.08f,Quaternion.identity);yield return new WaitForSeconds(3);Verify("gold pickup attraction reaches shared wallet",flow.Gold==goldBefore+10 && economy.PendingGold==0);Verify("collected gold cannot pay twice",!goldPickup.Collect());
            var dustStone=economy.Stones.First(s=>!s.gold);var dustEntity=dustStone.GetComponent<CombatEntity>();Verify("dust stone keeps two health after one hit",dustEntity.Health==2);Vector3 dustPosition=dustStone.transform.position;
            int combat=candidates.First(i=>run.Session.Layout.Connected(0,i));EconomyTravel(combat);yield return null;EconomyTravel(0);yield return null;
            Verify("destroyed gold stone remains absent on revisit",!economy.Stones.Any(s=>s.gold));dustStone=economy.Stones.First(s=>!s.gold);dustEntity=dustStone.GetComponent<CombatEntity>();Verify("partial dust stone health survives revisit",dustEntity.Health==2);Verify("partial dust stone retains original max health",dustEntity.maxHealth==3);Verify("dust stone original position survives revisit",Vector3.Distance(dustPosition,dustStone.transform.position)<.01f);
            player.Relocate(dustPosition+Vector3.up*.08f,Quaternion.identity);dustEntity.Damage(10000,player);yield return new WaitForSeconds(.01f);int dustBefore=p.DreamDust;dustEntity.Damage(10000,player);Verify("third dust hit releases sixteen dream dust",economy.PendingDust==16 && p.DreamDust==dustBefore);yield return new WaitForSeconds(.22f);Capture("economy-dust-pickups");
            player.Relocate(dustPosition+Vector3.right*40,Quaternion.identity);yield return new WaitForSeconds(.1f);Verify("dream dust stays in flight before distant collection",economy.PendingDust>0);EconomyTravel(combat);yield return null;Verify("room transition collects remaining dust once",p.DreamDust==dustBefore+16 && economy.PendingDust==0);EconomyTravel(0);yield return null;Verify("destroyed dust stone remains absent on revisit",!economy.Stones.Any());
            int wellNode=economy.WellNodes.First();EconomyTravel(wellNode);yield return null;Verify("planned node generates original upgrade well",economy.HasWell);
            player.Relocate(economy.WellPosition+Vector3.right*10+Vector3.up*.08f,Quaternion.identity);Verify("distant well cannot open",!economy.OpenUpgrade());EconomyCamera(economy.WellPosition);yield return null;Capture("economy-upgrade-well");player.Relocate(economy.WellPosition+Vector3.up*.08f,Quaternion.identity);
            var random=new DewRandom(714);var memory=p.Roll(false,random);memory.definition=Array.FindIndex(p.catalog.memories,m=>m.kind==MemoryKind.DarkBolt);var water=p.Roll(false,random);water.definition=Array.FindIndex(p.catalog.memories,m=>m.kind==MemoryKind.SparklingWaterGun);var gem=p.Roll(true,random);gem.definition=Array.FindIndex(p.catalog.gems,g=>g.kind==GemKind.Wind);gem.quality=30;var bag=p.Roll(true,random);bag.definition=gem.definition;
            p.items.AddRange(new[]{memory,water,gem,bag});Verify("well test memory and gem equip into real slots",p.Equip(memory.id,1) && p.Equip(water.id,2) && p.Equip(gem.id,0));
            Verify("water memory has consumed charge before upgrading",p.TryCast(2,Vector3.forward));yield return new WaitForSeconds(.1f);int charges=p.Charges(2);p.AddDreamDust(600);
            Verify("nearby well opens edit flow",economy.OpenUpgrade() && economy.UpgradeActive && flow.Window==GameplayWindow.Skills);yield return null;
            Verify("well mode blocks ordinary equip unequip dismantle and upgrade",!p.CanEdit && !p.Equip(bag.id,3) && !p.Unequip(gem.id) && !p.Dismantle(bag.id) && !p.Upgrade(memory.id));
            Verify("well mode blocks dropping inventory",!flow.worldRewards.DropInventory(bag.id));
            Verify("well mode hides unrelated growth buttons",!p.view.merge.gameObject.activeSelf && !p.view.dismantle.gameObject.activeSelf && !p.view.drop.gameObject.activeSelf && !p.view.unequip.gameObject.activeSelf);
            p.Select(bag.id);Verify("unequipped bag item cannot be upgraded in well",!economy.CanUpgrade && !economy.ConfirmUpgrade());
            p.Select(memory.id);int dust=p.DreamDust;Verify("well memory upgrade receives real UI click",Click(p.view.upgrade));Verify("well memory upgrade increments level and consumes forty dust",memory.level==2 && p.DreamDust==dust-40 && economy.Upgrades==1);Verify("well remains open after successful action",economy.UpgradeActive);
            p.Select(gem.id);dust=p.DreamDust;Verify("well gem upgrade receives real UI click",Click(p.view.upgrade));Verify("well gem upgrade adds fifty original quality",gem.quality==80 && p.DreamDust==dust-38 && economy.Upgrades==2);
            foreach(int slot in new[]{0,3,4})
            {Verify("base skill slot selection receives UI click "+slot,Click(p.view.slotButtons[slot]));dust=p.DreamDust;Verify("base skill upgrade receives UI click "+slot,Click(p.view.upgrade));int index=slot==0?0:slot==3?1:2;Verify("base skill upgrade uses original cost and real combat level "+slot,flow.ranks[index]==2 && p.DreamDust==dust-40);}
            Verify("Q R D upgraded levels propagate to combat",p.Combat.cannonLevel==2 && p.Combat.burstLevel==2 && p.Combat.IdentityLevel==2);
            p.Select(water.id);dust=p.DreamDust;Verify("well water upgrade receives UI click",Click(p.view.upgrade));yield return null;Verify("upgrading charged memory retains consumed charges",water.level==2 && p.Charges(2)==charges && p.DreamDust==dust-40);
            Capture("economy-upgrade-ui");int upgradeCount=economy.Upgrades;flow.Back();yield return null;Verify("escape closes provider and restores inventory actions",!economy.UpgradeActive && p.view.merge.gameObject.activeSelf && flow.Window==GameplayWindow.None);
            player.GetComponent<CombatInput>().enabled=false;Verify("well may reopen after repeated upgrades",economy.OpenUpgrade());run.ShowMap(true);Verify("map closes upgrade provider",!economy.UpgradeActive && !economy.ConfirmUpgrade());yield return null;
            var mapNode=run.map.nodeParent.GetComponentsInChildren<OriginalWorldNode>().First(n=>n.Index==wellNode && n.gameObject.activeInHierarchy);Verify("visited well node displays original modifier icon",mapNode.modifierDots.Length>0 && mapNode.modifierDots[0].gameObject.activeInHierarchy && mapNode.modifierDots[0].sprite==economy.catalog.wellMapIcon);Capture("economy-well-map");run.ShowMap(false);player.GetComponent<CombatInput>().enabled=false;
            EconomyTravel(0);EconomyTravel(wellNode);yield return null;Verify("well successful action count survives revisit",economy.HasWell && economy.Upgrades==upgradeCount);
            player.Relocate(economy.WellPosition+Vector3.up*.08f,Quaternion.identity);Verify("well reopens after revisit",economy.OpenUpgrade());p.Select(gem.id);p.SpendDreamDust(p.DreamDust);int quality=gem.quality;Verify("insufficient dust does not upgrade or increment use count",!economy.ConfirmUpgrade() && gem.quality==quality && economy.Upgrades==upgradeCount);flow.Back();player.GetComponent<CombatInput>().enabled=false;
            economy.DropCurrency(false,40,player.transform.position+Vector3.right*30);Verify("pending dust exists before restart",economy.PendingDust==40);run.RestartRun();run.ShowMap(false);flow.Show(GameplayWindow.None);player.GetComponent<CombatInput>().enabled=false;yield return null;
            Verify("restart discards pending dust and restores zero wallet",p.DreamDust==0 && economy.PendingDust==0 && economy.PendingGold==0 && flow.Gold==0);Verify("restart resets all base memory levels",flow.ranks.All(r=>r==1) && p.Combat.IdentityLevel==1);Verify("restart restores initial two resource stones without duplicates",economy.Stones.Count()==2);Verify("restart clears active upgrade provider",!economy.UpgradeActive);
        }
    }
}
