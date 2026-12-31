using System;
using System.Linq;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using MZXFake.Combat;
using MZXFake.World;
namespace MZXFake.Gameplay
{
    public sealed partial class GameplaySmokeRunner
    {
        private IEnumerator VerifyHysteria()
        {
            var flow=run.flow;var p=flow.progression;var player=run.round.player;var combat=p.Combat;var service=flow.bossRewards;var h=combat.Hysteria;
            var d=p.catalog.memories.FirstOrDefault(m=>m.kind==MemoryKind.Hysteria);
            Verify("original unique memory and hero driver connected",d!=null && d.hysteria!=null && h!=null && service.uniqueReward==d.hysteria);if(d==null || h==null)yield break;
            var c=d.hysteria;
            Verify("source title rarity socket type and cooldown",d.title=="歇斯底里" && d.rarity==10 && d.cooldown==15 && d.icon!=null);
            Verify("source timing and damage coefficient",c.channel==.5f && c.duration==6 && c.interval==.55f && c.damageDelay==.05f && c.adFactor==1 && c.damageScaling==1 && c.procCoefficient==.6f);
            Verify("source healing and movement parameters",c.healAD==.125f && c.healScaling==.35f && c.healThreshold==.4f && c.healAmp==1.5f && c.dashDistance==1.6f && c.dashDuration==.125f);
            Verify("source 10 percent forest unique level",c.dropChance==.1f && c.forestLevelMin==1 && c.forestLevelMax==1);
            Verify("original six point claw polygon",c.range.shape==2 && c.range.points.Length==6 && c.range.points[3]==new Vector2(0,5));
            Verify("all seven original FX and four original animations",c.effects.Length==7 && c.effects.All(e=>e.prefab!=null) && c.animations.Length==4 && c.animations.All(a=>a.entries.All(e=>e.clip!=null)));
            foreach(var effect in c.effects)
            {
                Verify(effect.key+" generated FX contain no missing scripts",!effect.prefab.GetComponentsInChildren<Transform>(true).Any(t=>t.GetComponents<MonoBehaviour>().Any(b=>b==null)));
                Verify(effect.key+" original particles use supported shaders",effect.prefab.GetComponentsInChildren<Renderer>(true).All(r=>r.sharedMaterials.All(m=>m!=null && m.shader.isSupported && m.shader.name!="Hidden/InternalErrorShader")));
            }
            flow.Begin();run.ShowMap(false);player.GetComponent<CombatInput>().enabled=false;yield return null;
            var statusCorners=new Vector3[4];var difficultyCorners=new Vector3[4];run.statusText.rectTransform.GetWorldCorners(statusCorners);((RectTransform)flow.hud.transform.Find("Playing View/OriginalRunDifficulty")).GetWorldCorners(difficultyCorners);Verify("difficulty HUD does not overlap room status",difficultyCorners[1].y<statusCorners[0].y);
            var rng=new DewRandom(8192);var rolled=new HashSet<int>();for(int i=0;i<1000;i++){var item=p.Roll(false,rng);rolled.Add(item.definition);if(p.Rarity(item)!=0){Verify("common memory roll excludes unique",false);yield break;}}
            Verify("1000 common rolls retain exactly seven memories",rolled.Count==7 && !rolled.Contains(Array.IndexOf(p.catalog.memories,d)));
            int merchant=Array.FindIndex(run.Session.Layout.nodes,n=>n.type==WorldNodeType.Merchant);EconomyTravel(merchant);yield return null;
            Verify("merchant stocks exclude unique memories",p.Stock().Where(s=>!s.item.isGem).All(s=>p.Rarity(s.item)==0));
            for(int caseIndex=0;caseIndex<2;caseIndex++)
            {
                bool success=caseIndex==0;uint seed=1;while((new DewRandom(seed^0x68797374u).NextFloat()<.1f)!=success)seed++;
                run.seed=seed;run.RestartRun();run.ShowMap(false);flow.Show(GameplayWindow.None);player.GetComponent<CombatInput>().enabled=false;player.invulnerableUntil=999999;
                int boss=Array.FindIndex(run.Session.Layout.nodes,n=>n.type==WorldNodeType.ExitBoss);EconomyTravel(boss);yield return null;yield return ClearRoom(false);yield return WaitSoulReady();
                player.Relocate(service.SoulPosition+Vector3.up*.08f,Quaternion.identity);Verify("unique scenario soul opens "+success,service.OpenSoul());yield return null;service.SelectBase(0);Verify("unique scenario confirms actual soul "+success,service.Confirm());player.GetComponent<CombatInput>().enabled=false;
                float timeout=Time.realtimeSinceStartup+5;while(service.StardustReleased==0 && Time.realtimeSinceStartup<timeout)yield return null;
                Verify("unique roll follows stardust delay "+success,service.UniqueRolls==0 && service.ExitLocked);
                while(service.UniqueRolls==0 && Time.realtimeSinceStartup<timeout)yield return null;
                Verify("unique drop rolls once at original stage "+success,service.UniqueRolls==1 && (service.LastUniqueRoll<.1f)==success && service.ExitLocked);
                Verify("actual physical unique drop count "+success,service.UniqueDrops==(success?1:0) && flow.worldRewards.Drops.Count(x=>p.Rarity(x.item)==10)==(success?1:0));
                while(service.Phase!=BossSoulPhase.Unlocked && Time.realtimeSinceStartup<timeout)yield return null;
                Verify("unlock follows unique roll "+success,service.Phase==BossSoulPhase.Unlocked && !service.Confirm() && service.UniqueRolls==1);
                if(success)
                {
                    var drop=flow.worldRewards.Drops.Single(x=>p.Rarity(x.item)==10);Verify("unique appears at source level with real icon",drop.item.level==1 && !drop.item.isGem && p.Icon(drop.item)==d.icon);
                    player.Relocate(drop.position+Vector3.right*15,Quaternion.identity);Verify("unique pickup requires proximity",!flow.worldRewards.Pickup(drop));
                    yield return new WaitForSeconds(.6f);EconomyCamera(drop.position);yield return null;Capture("hysteria-unique-drop");
                    int id=drop.item.id;int neighbor=Enumerable.Range(0,run.Session.Layout.nodes.Length).First(i=>run.Session.Layout.Connected(boss,i));EconomyTravel(neighbor);yield return null;EconomyTravel(boss);yield return null;
                    Verify("unclaimed unique survives leaving and returning",flow.worldRewards.Drops.Any(x=>x.item.id==id) && service.UniqueRolls==1);
                    drop=flow.worldRewards.Drops.Single(x=>x.item.id==id);player.Relocate(drop.position+Vector3.up*.08f,Quaternion.identity);Verify("physical pickup auto equips W",flow.worldRewards.Pickup(drop) && p.Equipped(1)?.id==id);
                    Verify("unique pickup cannot duplicate",!flow.worldRewards.Pickup(drop) && p.items.Count(i=>i.id==id)==1);
                    Verify("unique caption and inventory description",p.Caption(drop.item).Contains("独特") && p.Description(drop.item).Contains("40%"));
                }
            }
            run.RestartRun();run.ShowMap(false);flow.Show(GameplayWindow.None);player.GetComponent<CombatInput>().enabled=false;int combatNode=Enumerable.Range(0,run.Session.Layout.nodes.Length).First(i=>run.Session.Layout.nodes[i].type==WorldNodeType.Combat);EconomyTravel(combatNode);yield return null;yield return ClearRoom(false);
            Verify("new run clears unique roll drops and inventory",service.UniqueRolls==0 && service.UniqueDrops==0 && !p.items.Any(i=>p.Rarity(i)==10));service.ClearRoomTransient();flow.economy.FlushPickups();
            var ground=run.encounter.Room.areas[0].nodes[0];if(NavMesh.SamplePosition(ground,out var floor,20,NavMesh.AllAreas))ground=floor.position+Vector3.up*.08f;
            Vector3 direction=Vector3.forward;for(int i=0;i<8;i++){var v=Quaternion.Euler(0,i*45,0)*Vector3.forward;if(!NavMesh.Raycast(ground,ground+v*8,out var hit,NavMesh.AllAreas)){direction=v;break;}}
            var rotation=Quaternion.LookRotation(direction);var side=Vector3.Cross(Vector3.up,direction);var targets=new List<CombatEntity>();var monster=run.encounter.catalog.monsters.First(m=>m.kind==ForestMonsterKind.Scarab);
            for(int i=0;i<3;i++){var obj=Instantiate(monster.prefab);obj.SetActive(false);var ai=obj.GetComponent<ForestEnemy>();ai.definition=monster;ai.enabled=false;var entity=obj.GetComponent<CombatEntity>();entity.maxHealth=200000;entity.ResetEntity();entity.armor=0;entity.crowdControlImmune=true;obj.SetActive(true);Physics.IgnoreCollision(entity.GetComponent<CharacterController>(),player.GetComponent<CharacterController>());targets.Add(entity);}
            void Place(){combat.CancelActions();player.ClearControl();player.Relocate(ground,rotation);targets[0].Relocate(ground+direction*3+side*.7f,rotation);targets[1].Relocate(ground+direction*3-side*.7f,rotation);targets[2].Relocate(ground+direction*3+side*10,rotation);foreach(var t in targets){t.Elements?.Clear();t.invulnerableUntil=0;}}
            p.ResetProgress();var unique=p.CreateUnique(MemoryKind.Hysteria,1);p.ReceiveWorldItem(unique);var other=p.Roll(false,new DewRandom(818));p.items.Add(other);p.Equip(other.id,2);Place();player.invulnerableUntil=0;player.Heal(99999);player.Damage(50,targets[0],pure:true);combat.Submit(new CombatCommand{aimPoint=ground+direction*30});
            Verify("W begins real source channel",p.TryCast(1,direction) && h.Channeling && !h.Active);Verify("channel locks other memory",!p.TryCast(2,direction));
            float start=Time.time;yield return new WaitForSeconds(.25f);Verify("channel retains half second source windup",h.Channeling && h.Claws==0);Capture("hysteria-channel");
            float timeoutActive=Time.realtimeSinceStartup+2;while(!h.Active && Time.realtimeSinceStartup<timeoutActive)yield return null;
            Verify("channel completes and status starts six seconds",h.Active && Time.time-start>=.49f && h.Remaining>5.9f);
            Verify("unstoppable blocks stun without invulnerability",!player.ApplyStun(1) && player.unstoppableUntil>Time.time && player.invulnerableUntil<Time.time);
            float health=player.Health;player.Damage(10,targets[0],pure:true);Verify("active Hysteria still takes real damage",Mathf.Abs(health-player.Health-10)<.01f);
            float remain=h.Remaining;flow.Show(GameplayWindow.Pause);yield return new WaitForSecondsRealtime(.15f);Verify("pause freezes status and blocks casts",h.Remaining==remain && !p.TryCast(2,direction));flow.Show(GameplayWindow.None);player.GetComponent<CombatInput>().enabled=false;
            int basic=combat.BasicAttackCount,charges=combat.BurstCharges;combat.Submit(new CombatCommand{aimPoint=ground+direction*30,attack=true,handCannon=true,burst=true,memoryE=true});yield return null;
            Verify("active status locks gun Q R and other memory",combat.BasicAttackCount==basic && combat.BurstCharges==charges && combat.HandCannonCooldownRemaining==0 && !p.TryCast(2,direction));
            float deadline=Time.realtimeSinceStartup+2;while(h.Hits==0 && Time.realtimeSinceStartup<deadline)yield return null;
            Verify("first claw is right and hits two entities once",h.Claws==1 && h.RightClaws[0] && h.Hits==2 && h.HealEvents==2,"claws="+h.Claws+" hits="+h.Hits);
            Verify("actual claw waits original damage delay",h.LastHitDelay>=.049f && h.LastHitDelay<.12f,"delay="+h.LastHitDelay);
            Verify("claw dispatches dark damage",targets[0].LastDamageElement==CombatElement.Dark && targets[1].LastDamageElement==CombatElement.Dark && targets[2].LastDamageAmount==0);
            Verify("each hit heals source AD ratio",Mathf.Abs(h.LastHeal-combat.EffectiveAD*.125f)<.01f && !h.LastHealAmplified);
            var hud=flow.hud.GetComponentsInChildren<MZXFake.UI.OriginalSkillHud>(true).First(s=>s.skillType==1);hud.RefreshNow();Verify("source HUD shows status remaining rather than frozen cooldown",Mathf.Abs(hud.cooldownFill.fillAmount-h.Remaining/6)<.02f && hud.cooldownText.Text==Mathf.CeilToInt(h.Remaining).ToString());Verify("original weapon renderers hidden during status",player.visuals.GetComponentsInChildren<Renderer>(true).Where(r=>r.GetComponentsInParent<Transform>(true).Any(t=>t.name=="Enfield")).All(r=>!r.enabled));Capture("hysteria-right-claw");
            while(h.ClawDisplacing)yield return null;int dodge=combat.DodgeCharges;combat.Submit(new CombatCommand{aimPoint=ground+direction*30,dodge=true,movement=side});yield return null;Verify("movement skill remains castable during Hysteria",combat.DodgeCharges==dodge-1 && combat.IsDisplacing);
            while(h.Claws<2 && Time.realtimeSinceStartup<deadline)yield return null;Verify("claws alternate left after right",h.Claws>=2 && !h.RightClaws[1]);Capture("hysteria-left-claw");
            deadline=Time.realtimeSinceStartup+8;while(h.Active && Time.realtimeSinceStartup<deadline)yield return null;
            Verify("six second status ends and starts full cooldown",!h.BlocksAbilities && Math.Abs(p.Remaining(1)+Time.time-h.EndedAt-15)<.03f,"remaining="+p.Remaining(1)+" elapsed since end="+(Time.time-h.EndedAt));
            Verify("normal attack speed claw cadence follows source",h.ClawTimes.Count>=9 && h.ClawTimes.Skip(1).Select((t,i)=>t-h.ClawTimes[i]).All(dt=>dt>=.54f && dt<.85f));
            Verify("normal finish restores controls and weapons",player.unstoppableUntil<=Time.time && player.visuals.GetComponentsInChildren<Renderer>(true).Where(r=>r.GetComponentsInParent<Transform>(true).Any(t=>t.name=="Enfield")).All(r=>r.enabled));
            yield return new WaitForSeconds(3.1f);Verify("completed effects leave no live Hysteria FX",h.ActiveEffects==0);
            unique.level=4;var silver=p.Roll(true,new DewRandom(849));silver.definition=Array.FindIndex(p.catalog.gems,g=>g.kind==GemKind.Quicksilver);silver.quality=30;p.items.Add(silver);p.Equip(silver.id,1);var wind=p.Roll(true,new DewRandom(850));wind.definition=Array.FindIndex(p.catalog.gems,g=>g.kind==GemKind.Wind);wind.quality=30;p.items.Add(wind);p.Equip(wind.id,1);Place();p.ReduceCooldownRatio(1,1);player.invulnerableUntil=0;player.Heal(99999);player.Damage(player.Health-player.maxHealth*.15f,targets[0],pure:true);combat.Submit(new CombatCommand{aimPoint=ground+direction*30});Verify("leveled Hysteria recasts",p.TryCast(1,direction));
            while(!h.Active)yield return null;Verify("level scaling follows original independent damage and healing",Mathf.Abs(h.DamageAmount-combat.EffectiveAD*1.75f)<.01f && Mathf.Abs(h.HealingAmount-combat.EffectiveAD*.125f*1.2625f)<.01f);
            Verify("Quicksilver cast gain combines with negative fifty source speed effect",p.gemRuntime.Speed>0 && Math.Abs(player.MovementMultiplier-(.5f+p.gemRuntime.Speed*.01f))<.01f,"speed="+p.gemRuntime.Speed+" multiplier="+player.MovementMultiplier);
            Verify("Wind cast gain increases actual Hysteria attack speed",p.gemRuntime.Haste>0 && player.AttackMultiplier>1);
            deadline=Time.realtimeSinceStartup+2;while(h.HealEvents==0 && Time.realtimeSinceStartup<deadline)yield return null;
            Verify("low health critical-marked heal amplifies by 2.5",h.LastHealAmplified && Math.Abs(h.LastHeal-h.HealingAmount*2.5f)<.01f);
            Verify("actual low health restores one heal per target",Math.Abs(player.Health-(player.maxHealth*.15f+h.HealRequested))<.02f);
            var haste=player.GetComponent<GemAllyBuff>()??player.gameObject.AddComponent<GemAllyBuff>();haste.Apply(100,2);int firstFast=h.Claws;deadline=Time.realtimeSinceStartup+2;while(h.Claws<firstFast+3 && Time.realtimeSinceStartup<deadline)yield return null;
            Verify("actual attack speed doubles source claw frequency",h.Claws>=firstFast+3 && h.ClawTimes.Last()-h.ClawTimes[h.ClawTimes.Count-2]<.32f);haste.Clear();
            remain=p.Remaining(1);p.ReduceCooldownRatio(1,.25f);Verify("gem cooldown reduction applies while status owns lock",Mathf.Abs(p.Remaining(1)-remain*.75f)<.01f);
            flow.Show(GameplayWindow.Skills);Verify("unequipping active unique cancels and unlocks",p.Unequip(unique.id) && !h.BlocksAbilities && p.Remaining(1)>0);flow.Show(GameplayWindow.None);player.GetComponent<CombatInput>().enabled=false;p.Equip(unique.id,1);p.ReduceCooldownRatio(1,1);combat.Submit(new CombatCommand{aimPoint=ground+direction*30});p.TryCast(1,direction);yield return new WaitForSeconds(.6f);player.invulnerableUntil=0;player.Damage(999999,targets[0],pure:true);
            Verify("death cancels status cooldown lock and unstoppable",!player.IsAlive && !h.BlocksAbilities && player.unstoppableUntil==0);player.ResetEntity();flow.Show(GameplayWindow.None);player.GetComponent<CombatInput>().enabled=false;combat.ResetCombat();p.ReduceCooldownRatio(1,1);combat.Submit(new CombatCommand{aimPoint=ground+direction*30});p.TryCast(1,direction);yield return new WaitForSeconds(.6f);
            var replacement=p.Roll(false,new DewRandom(992));p.items.Add(replacement);Verify("replacement memory cancels status without cooldown reset",p.Equip(replacement.id,1) && !h.BlocksAbilities && p.Remaining(1)>0);
            p.Equip(unique.id,1);p.ReduceCooldownRatio(1,1);combat.Submit(new CombatCommand{aimPoint=ground+direction*30});p.TryCast(1,direction);yield return new WaitForSeconds(.6f);int exit=Enumerable.Range(0,run.Session.Layout.nodes.Length).First(i=>run.Session.Layout.Connected(run.Session.CurrentNode,i));EconomyTravel(exit);yield return null;Verify("travel cancels old room status while retaining cooldown",!h.BlocksAbilities && p.Remaining(1)>0);
            p.ReduceCooldownRatio(1,1);combat.Submit(new CombatCommand{aimPoint=player.transform.position+direction*30});p.TryCast(1,direction);yield return new WaitForSeconds(.1f);run.RestartRun();run.ShowMap(false);flow.Show(GameplayWindow.None);player.GetComponent<CombatInput>().enabled=false;yield return null;Verify("restart during channel leaves no lock or FX",!h.BlocksAbilities && p.Remaining(1)==0 && p.items.Count==0 && h.ActiveEffects==0);
            foreach(var target in targets){target.gameObject.SetActive(false);Destroy(target.gameObject);}yield return VerifyHysteriaGPU(c);Capture("hysteria-final");
        }
        private IEnumerator VerifyHysteriaGPU(HysteriaCatalog catalog)
        {
            var cameraObject=new GameObject("HysteriaOffscreenGPU");var camera=cameraObject.AddComponent<Camera>();camera.enabled=false;camera.orthographic=true;camera.orthographicSize=6;camera.clearFlags=CameraClearFlags.SolidColor;camera.backgroundColor=Color.black;camera.cullingMask=1<<31;camera.farClipPlane=50;camera.transform.position=new Vector3(9000,6,-10);camera.transform.LookAt(new Vector3(9000,1,0));var data=UnityEngine.Rendering.Universal.CameraExtensions.GetUniversalAdditionalCameraData(camera);data.volumeLayerMask=0;data.renderPostProcessing=false;
            var rt=new RenderTexture(640,360,24,RenderTextureFormat.ARGBHalf);rt.Create();
            foreach(var e in catalog.effects)
            {
                var fx=Instantiate(e.prefab,new Vector3(9000,0,0),Quaternion.identity);foreach(var t in fx.GetComponentsInChildren<Transform>(true))t.gameObject.layer=31;OriginalLootVisual.Play(fx);yield return null;
                int particleCount=0,visible=0,pink=0;bool finite=true;Texture2D preview=null;
                foreach(float age in new[]{.08f,.2f,.5f,1f})
                {
                    foreach(var ps in fx.GetComponentsInChildren<ParticleSystem>(true)){ps.Simulate(age,false,true,true);ps.Pause(false);}particleCount=Mathf.Max(particleCount,fx.GetComponentsInChildren<ParticleSystem>(true).Sum(p=>p.particleCount));
                    UnityEngine.Rendering.RenderPipeline.SubmitRenderRequest(camera,new UnityEngine.Rendering.Universal.UniversalRenderPipeline.SingleCameraRequest{destination=rt});var old=RenderTexture.active;RenderTexture.active=rt;var texture=new Texture2D(640,360,TextureFormat.RGBAFloat,false);texture.ReadPixels(new Rect(0,0,640,360),0,0);texture.Apply();RenderTexture.active=old;var pixels=texture.GetPixels();
                    int count=pixels.Count(p=>p.r+p.g+p.b>.01f);pink=Mathf.Max(pink,pixels.Count(p=>p.r>.98f && p.b>.98f && p.g<.01f));finite&=pixels.All(p=>!float.IsNaN(p.r) && !float.IsInfinity(p.r) && !float.IsNaN(p.g) && !float.IsInfinity(p.g) && !float.IsNaN(p.b) && !float.IsInfinity(p.b));
                    if(age==.2f && (e.key.EndsWith("fxRight") || e.key.EndsWith("fxLeft")))
                    {
                        var materials=fx.GetComponentsInChildren<Renderer>(true).SelectMany(r=>r.sharedMaterials).Distinct().Where(m=>m.HasProperty("Main_tex")).ToArray();
                        Verify(e.key+" binds original slash atlas to shader input",materials.Length>0 && materials.All(m=>m.GetTexture("Main_tex")!=null && m.GetTexture("_MZXMainTex")==m.GetTexture("Main_tex")));
                        camera.backgroundColor=Color.gray;UnityEngine.Rendering.RenderPipeline.SubmitRenderRequest(camera,new UnityEngine.Rendering.Universal.UniversalRenderPipeline.SingleCameraRequest{destination=rt});old=RenderTexture.active;RenderTexture.active=rt;var texturedProbe=new Texture2D(640,360,TextureFormat.RGBAFloat,false);texturedProbe.ReadPixels(new Rect(0,0,640,360),0,0);texturedProbe.Apply();RenderTexture.active=old;var probePixels=texturedProbe.GetPixels();
                        foreach(var m in materials)m.SetTexture("_MZXMainTex",Texture2D.whiteTexture);
                        UnityEngine.Rendering.RenderPipeline.SubmitRenderRequest(camera,new UnityEngine.Rendering.Universal.UniversalRenderPipeline.SingleCameraRequest{destination=rt});old=RenderTexture.active;RenderTexture.active=rt;var untextured=new Texture2D(640,360,TextureFormat.RGBAFloat,false);untextured.ReadPixels(new Rect(0,0,640,360),0,0);untextured.Apply();RenderTexture.active=old;var untexturedPixels=untextured.GetPixels();double difference=0;for(int i=0;i<probePixels.Length;i++)difference+=Math.Abs(probePixels[i].r-untexturedPixels[i].r)+Math.Abs(probePixels[i].g-untexturedPixels[i].g)+Math.Abs(probePixels[i].b-untexturedPixels[i].b);
                        foreach(var m in materials)m.SetTexture("_MZXMainTex",m.GetTexture("Main_tex"));Destroy(untextured);Destroy(texturedProbe);camera.backgroundColor=Color.black;Verify(e.key+" original atlas changes actual GPU pixels",difference>100,"HDR delta="+difference);
                    }
                    if(count>visible){if(preview!=null)Destroy(preview);preview=texture;visible=count;}else Destroy(texture);
                }
                Verify(e.key+" original emitters produce live particles",particleCount>0,"particles="+particleCount);
                Verify(e.key+" renders visible finite GPU pixels",visible>8 && finite,"pixels="+visible);
                Verify(e.key+" GPU has no pink error material",pink<640*360*.01f,"pink="+pink);
                if(preview!=null){if(capture){var image=new Texture2D(640,360,TextureFormat.RGBA32,false);image.SetPixels(preview.GetPixels());image.Apply();System.IO.File.WriteAllBytes(System.IO.Path.Combine(System.IO.Path.GetDirectoryName(output),"hysteria-gpu-"+e.key+".png"),image.EncodeToPNG());Destroy(image);}Destroy(preview);}
                fx.SetActive(false);Destroy(fx);yield return null;
            }
            rt.Release();Destroy(rt);Destroy(cameraObject);
        }
    }
}
