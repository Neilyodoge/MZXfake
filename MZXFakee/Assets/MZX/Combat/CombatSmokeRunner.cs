using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using MZXFake.Combat;

namespace MZXFake.Testing
{
    public sealed class CombatSmokeRunner : MonoBehaviour
    {
        [Serializable] private class Check { public string name;public bool passed;public string details; }
        [Serializable] private class Report { public string utc;public string unity;public string sourceVersion;public bool passed;public List<Check> checks;public List<string> runtimeErrors; }
        private readonly List<Check> checks=new List<Check>();
        private readonly List<string> errors=new List<string>();
        private PrototypeRound round;
        private LacertaCombat combat;
        private CombatEntity player;
        private Vector3 basis;
        private bool finished;
        private string reportPath;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Boot()
        {
            if(Array.IndexOf(Environment.GetCommandLineArgs(),"--mzx-test")<0)return;
            new GameObject("BackgroundCombatTests").AddComponent<CombatSmokeRunner>();
        }

        private void Awake()
        {
            Application.runInBackground=true; Application.targetFrameRate=60;
            var args=Environment.GetCommandLineArgs();
            int p=Array.IndexOf(args,"--mzx-report");
            reportPath=p>=0 && p+1<args.Length?args[p+1]:Path.Combine(Application.dataPath,"../combat-test-report.json");
            Application.logMessageReceived+=OnLog;
        }
        private void OnLog(string message,string stack,LogType type)
        {
            if(type==LogType.Error || type==LogType.Exception || type==LogType.Assert)errors.Add(message+"\n"+stack);
        }

        private IEnumerator Start()
        {
            yield return null;
            round=FindObjectOfType<PrototypeRound>(); player=round.player;combat=player.GetComponent<LacertaCombat>();
            player.GetComponent<CombatInput>().enabled=false;
            AudioListener.volume=0;
            basis=new Vector3(-72f,50.06f,0f);
            var floor=new GameObject("InvisibleTestCollisionFloor").AddComponent<BoxCollider>();
            floor.size=new Vector3(80f,1f,80f);floor.transform.position=new Vector3(-72f,49.5f,0f);
            Setup();
            Verify("original art bindings",combat.art.projectile!=null && combat.art.attack!=null && combat.art.dodge!=null && combat.muzzle!=null,"Original model, projectile, attack and dodge clips bound");
            Verify("original humanoid avatar",player.visuals.animator.avatar.isValid && player.visuals.animator.avatar.isHuman,"Restored original humanoid avatar");
            var hand=player.visuals.animator.GetBoneTransform(HumanBodyBones.RightHand);
            Quaternion before=hand.localRotation;
            combat.Submit(new CombatCommand{movement=Vector3.right,aimPoint=basis+Vector3.forward*10});
            yield return new WaitForSeconds(.3f);
            combat.Submit(new CombatCommand{aimPoint=basis+Vector3.forward*10});
            Verify("movement",player.transform.position.x-basis.x>1.2f,"distance="+(player.transform.position.x-basis.x));
            Verify("original animation playback",Quaternion.Angle(before,hand.localRotation)>.1f,"right-hand rotation delta="+Quaternion.Angle(before,hand.localRotation));

            Verify("eight directional original clips",player.visuals.HasDirectionalAnimation && combat.art.runDirections.Length==8 && Array.TrueForAll(combat.art.runDirections,x=>x!=null),"All eight original movement clips bound");
            Verify("hand cannon original clips",combat.art.cannonPrepare!=null && combat.art.cannonFire!=null,"Original preparation and fire clips bound");
            for(int i=0;i<8;i++)
            {
                Setup();Vector3 move=Quaternion.Euler(0,i*45f,0)*Vector3.forward;
                combat.Submit(new CombatCommand{movement=move,aimPoint=basis+Vector3.forward*20});yield return new WaitForSeconds(.1f);
                Verify("directional movement "+i,player.visuals.DominantDirection==i && player.visuals.DirectionWeight(i)>.9f,"selected="+player.visuals.DominantDirection+", weight="+player.visuals.DirectionWeight(i));
            }
            Setup();combat.Submit(new CombatCommand{movement=Quaternion.Euler(0,22.5f,0)*Vector3.forward,aimPoint=basis+Vector3.forward*20});yield return new WaitForSeconds(.1f);
            Verify("adjacent directional blending",Near(player.visuals.DirectionWeight(0),.5f,.08f)&&Near(player.visuals.DirectionWeight(1),.5f,.08f),"weights="+player.visuals.DirectionWeight(0)+","+player.visuals.DirectionWeight(1));

            Setup();Place(0,new Vector3(0,0,3));
            float hp=Target(0).Health;
            combat.Submit(new CombatCommand{aimPoint=basis+Vector3.forward*10,attack=true});
            yield return new WaitForSeconds(.2f);
            combat.Submit(new CombatCommand{aimPoint=basis+Vector3.forward*10});
            Verify("rifle damage",Near(hp-Target(0).Health,43),"damage="+(hp-Target(0).Health));
            Verify("rifle friendly fire",Near(player.Health,220),"player HP="+player.Health);
            yield return new WaitForSeconds(.6f);
            Verify("rifle one command release",Near(hp-Target(0).Health,43),"damage remains="+(hp-Target(0).Health));

            Setup();Place(0,new Vector3(0,0,11));
            combat.Submit(new CombatCommand{aimPoint=basis+Vector3.forward*20,attack=true});
            yield return new WaitForSeconds(.25f);combat.Submit(new CombatCommand{aimPoint=basis+Vector3.forward*20});
            Verify("rifle range limit",Near(Target(0).Health,185),"11m target HP="+Target(0).Health);

            Setup();Place(0,new Vector3(0,0,4));
            var wall=new GameObject("InvisibleProjectileTestWall").AddComponent<BoxCollider>();wall.size=new Vector3(3,3,.2f);wall.transform.position=basis+new Vector3(0,1.2f,2f);Physics.SyncTransforms();
            combat.Submit(new CombatCommand{aimPoint=basis+Vector3.forward*20,attack=true});
            yield return new WaitForSeconds(.25f);combat.Submit(new CombatCommand{aimPoint=basis+Vector3.forward*20});
            Verify("rifle terrain obstruction",Near(Target(0).Health,185),"HP behind wall="+Target(0).Health);
            Destroy(wall.gameObject);yield return null;

            Setup();for(int i=0;i<4;i++)Place(i,new Vector3(0,0,2+i*2));
            var projectile=Instantiate(combat.art.burstProjectile,basis+Vector3.up*.8f,Quaternion.identity).AddComponent<CombatProjectile>();
            projectile.Initialize(player,Vector3.forward,85,12,51.6f,combat.art.hitEffect,3);
            yield return new WaitForSeconds(.3f);
            Verify("projectile penetration order",Near(Target(0).Health,133.4f)&&Near(Target(1).Health,133.4f)&&Near(Target(2).Health,133.4f)&&Near(Target(3).Health,185),"HP="+Target(0).Health+","+Target(1).Health+","+Target(2).Health+","+Target(3).Health);
            Verify("projectile cleanup",FindObjectsOfType<CombatProjectile>().Length==0,"active="+FindObjectsOfType<CombatProjectile>().Length);

            Setup();Place(0,new Vector3(0,0,4));
            combat.Submit(new CombatCommand{aimPoint=basis+Vector3.forward*20,burst=true});
            yield return new WaitForSeconds(.75f);
            Verify("quick trigger three shots",Near(185-Target(0).Health,154.8f),"damage="+(185-Target(0).Health));
            Verify("quick trigger charge spent",combat.BurstCharges==2,"charges="+combat.BurstCharges);
            Time.timeScale=8f;yield return new WaitForSeconds(14.1f);Time.timeScale=1f;
            Verify("quick trigger recharge",combat.BurstCharges==3,"charges="+combat.BurstCharges);

            Setup();Place(0,new Vector3(0,0,2));Place(1,new Vector3(2,0,5));Place(2,new Vector3(5,0,2));Place(3,new Vector3(0,0,-6));
            Vector3 closeBefore=Target(0).transform.position;
            combat.Submit(new CombatCommand{aimPoint=basis+Vector3.forward*20,handCannon=true});
            yield return new WaitForSeconds(.8f);
            Verify("hand cannon near/far damage",Near(185-Target(0).Health,73.8f)&&Near(185-Target(1).Health,32.8f),"near="+(185-Target(0).Health)+", far="+(185-Target(1).Health));
            Verify("hand cannon polygon exclusion",Near(Target(2).Health,185)&&Near(Target(3).Health,185),"side="+Target(2).Health+", behind="+Target(3).Health);
            Verify("hand cannon knockback",Near(Target(0).transform.position.z-closeBefore.z,4f,.15f),"distance="+(Target(0).transform.position.z-closeBefore.z));
            Verify("hand cannon recoil",Near(basis.z-player.transform.position.z,2.75f,.15f),"distance="+(basis.z-player.transform.position.z));
            float nearAfter=Target(0).Health;Teleport(player,basis);Place(0,new Vector3(0,0,2));
            combat.Submit(new CombatCommand{aimPoint=basis+Vector3.forward*20,handCannon=true});
            yield return new WaitForSeconds(.3f);
            Verify("hand cannon cooldown",Near(Target(0).Health,nearAfter),"HP unchanged="+Target(0).Health);

            Setup();Place(0,new Vector3(0,0,2));Place(1,new Vector3(0,0,5));Place(2,new Vector3(0,0,-3));
            combat.Submit(new CombatCommand{aimPoint=basis+Vector3.forward*20,handCannon=true});
            yield return new WaitForSeconds(.8f);
            Verify("knockback/recoil collision stop",Target(0).transform.position.z<4.3f && player.transform.position.z>-2.3f && player.transform.position.z<-1.5f,"knockback end="+Target(0).transform.position.z+", recoil end="+player.transform.position.z);

            Setup();
            combat.Submit(new CombatCommand{movement=Vector3.forward,aimPoint=basis+Vector3.forward*20,dodge=true});
            yield return new WaitForSeconds(.05f);
            player.Damage(100,Target(0));
            Verify("dodge invulnerability",Near(player.Health,220),"HP="+player.Health);
            combat.Submit(new CombatCommand{aimPoint=basis+Vector3.forward*20});
            yield return new WaitForSeconds(.32f);
            player.Damage(100,Target(0));
            Verify("dodge immunity expiry",Near(player.Health,120),"HP="+player.Health);
            Verify("dodge distance/charge",Near(player.transform.position.z-basis.z,5f,.2f)&&combat.DodgeCharges==1,"distance="+(player.transform.position.z-basis.z)+", charges="+combat.DodgeCharges);
            yield return new WaitForSeconds(3.4f);
            Verify("dodge recharge",combat.DodgeCharges==2,"charges="+combat.DodgeCharges);

            Setup();Place(0,new Vector3(0,0,1.3f));var enemy=round.enemies[0];enemy.movementSpeed=0f;enemy.enabled=true;
            yield return new WaitForSeconds(.2f);
            Verify("enemy attack windup",Near(player.Health,220),"HP before impact="+player.Health);
            yield return new WaitForSeconds(.45f);
            Verify("enemy attack damage",Near(player.Health,184),"HP after impact="+player.Health);
            enemy.enabled=false;
            player.Damage(1000,Target(0));yield return null;
            Verify("player death/defeat",!player.IsAlive && round.Outcome=="Defeat","outcome="+round.Outcome);
            round.ResetRound();yield return null;
            Verify("round reset",player.IsAlive && Near(player.Health,220) && combat.BurstCharges==3 && combat.DodgeCharges==2 && round.EnemiesRemaining==4 && FindObjectsOfType<CombatProjectile>().Length==0,"outcome="+round.Outcome+", enemies="+round.EnemiesRemaining);
            for(int i=0;i<4;i++){round.enemies[i].enabled=false;Target(i).Damage(1000,player);}
            yield return null;
            Verify("enemy death/victory",round.Outcome=="Victory" && round.EnemiesRemaining==0,"outcome="+round.Outcome);

            var charges=new SkillCharges(3,14);charges.TrySpend();charges.TrySpend();charges.Tick(14);
            Verify("serial charge recovery",charges.Available==2,"charges after 2 spends and 14s="+charges.Available);
            charges.Tick(14);Verify("serial full recovery",charges.Available==3,"charges after 28s="+charges.Available);

            var hud=FindObjectOfType<MZXFake.UI.OriginalCombatHud>();
            Verify("original HUD bindings",hud!=null && hud.Bound && Array.TrueForAll(hud.skills,x=>x.Bound && x.icon.sprite!=null),"Original health, Q/R/dodge sprites and state references");
            Verify("original numeric font",hud.healthText.Font!=null && hud.healthText.Font.atlasTexture!=null && hud.healthText.Font.HasCharacter('0') && hud.healthText.Font.HasCharacter('/'),"Recovered original glyph table and atlas");
            hud.RefreshNow();
            Verify("victory UI",hud.resultView.activeSelf && hud.resultTitle.text=="战斗胜利","result="+hud.resultTitle.text);
            hud.restartButton.onClick.Invoke();yield return null;hud.RefreshNow();
            Verify("restart UI action",player.IsAlive && round.Outcome=="Fighting" && !hud.resultView.activeSelf,"Button resets combat and closes result view");
            Canvas.ForceUpdateCanvases();var labelMesh=hud.healthText.canvasRenderer.GetMesh();
            Verify("numeric label geometry",labelMesh!=null && labelMesh.vertexCount>0,"vertices="+(labelMesh==null?0:labelMesh.vertexCount));
            Setup();hud.RefreshNow();
            var resetBars=FindObjectsOfType<MZXFake.UI.OriginalWorldHealthBar>();
            foreach(var resetBar in resetBars)resetBar.RefreshNow();
            Canvas.ForceUpdateCanvases();
            var resetMesh=hud.healthFill.canvasRenderer.GetMesh();
            Verify("restart resets HUD and overhead health immediately",Near(hud.healthFill.fillAmount,1) && resetMesh!=null && Near(resetMesh.bounds.size.x/hud.healthFill.rectTransform.rect.width,1,.02f) && Array.TrueForAll(resetBars,x=>Near(x.fill.fillAmount,1)),"HUD="+hud.healthFill.fillAmount+", overhead="+string.Join(",",Array.ConvertAll(resetBars,x=>x.fill.fillAmount.ToString())));
            player.Damage(100,Target(0));yield return null;hud.RefreshNow();
            Verify("HUD damage update",Near(hud.healthFill.fillAmount,120f/220f) && hud.healthText.Text=="120 / 220","fill="+hud.healthFill.fillAmount+", text="+hud.healthText.Text);
            var bars=FindObjectsOfType<MZXFake.UI.OriginalWorldHealthBar>();
            Verify("world health bar bindings",bars.Length==5 && Array.TrueForAll(bars,x=>x.Bound),"bound bars="+bars.Length);
            Target(0).Damage(43,player);
            var targetBar=Array.Find(bars,x=>x.target==Target(0));targetBar.RefreshNow();
            Verify("world health bar damage",Near(targetBar.fill.fillAmount,142f/185f),"fill="+targetBar.fill.fillAmount);
            combat.Submit(new CombatCommand{aimPoint=basis+Vector3.forward*20,handCannon=true});yield return new WaitForSeconds(.2f);
            var q=Array.Find(hud.skills,x=>x.skillType==0);q.RefreshNow();
            Verify("Q cooldown HUD",q.cooldownFill.fillAmount>.9f && q.cooldownText.Text=="6","fill="+q.cooldownFill.fillAmount+", text="+q.cooldownText.Text);
            Setup();combat.Submit(new CombatCommand{aimPoint=basis+Vector3.forward*20,burst=true});yield return new WaitForSeconds(.6f);
            var r=Array.Find(hud.skills,x=>x.skillType==3);r.RefreshNow();
            r.chargesText.ForceMeshUpdate();
            Verify("TMP charge text geometry",r.chargesText.textInfo.characterCount>0 && r.chargesText.textInfo.characterInfo[0].isVisible && r.chargesText.mesh.vertexCount>0,"characters="+r.chargesText.textInfo.characterCount);
            Verify("R charge HUD",r.chargesText.text=="2" && Near(r.cooldownFill.fillAmount,0f) && r.chargesFill.fillAmount>0f,"charges="+r.chargesText.text);
            player.Damage(1000,Target(0));yield return null;hud.RefreshNow();
            Verify("defeat UI",hud.resultView.activeSelf && hud.resultTitle.text=="梦境破碎","result="+hud.resultTitle.text);

            var deferred=Awaitable.NextFrameAsync().GetAwaiter();
            Verify("Awaitable frame delay",!deferred.IsCompleted,"Not completed in the caller frame");
            yield return null;yield return null;
            Verify("Awaitable next frame",deferred.IsCompleted,"Completed after a frame boundary");deferred.GetResult();
            int chainFrames=0;var chain=CompatibilityChain(x=>chainFrames=x).GetAwaiter();
            yield return null;yield return null;yield return null;
            Verify("Awaitable async builder",chain.IsCompleted && chainFrames>=2,"nested frame delays="+chainFrames);chain.GetResult();
            var failure=CompatibilityFailure().GetAwaiter();yield return null;yield return null;
            bool propagated=false;try{failure.GetResult();}catch(InvalidOperationException ex){propagated=ex.Message=="Expected compatibility exception";}
            Verify("Awaitable exception propagation",propagated,"Async exception observed by caller");
            using(var cancellation=new System.Threading.CancellationTokenSource())
            {
                var pending=Awaitable.NextFrameAsync(cancellation.Token).GetAwaiter();cancellation.Cancel();
                bool canceled=false;try{pending.GetResult();}catch(OperationCanceledException){canceled=true;}
                Verify("Awaitable pending cancellation",canceled,"Pending next-frame request canceled");
                var preCanceled=Awaitable.NextFrameAsync(cancellation.Token).GetAwaiter();canceled=false;
                try{preCanceled.GetResult();}catch(OperationCanceledException){canceled=true;}
                Verify("Awaitable pre-cancellation",canceled,"Pre-canceled token does not enqueue work");
            }
            Finish();
        }

        private static async Awaitable CompatibilityChain(Action<int> done)
        {
            int frame=Time.frameCount;await Awaitable.NextFrameAsync();await Awaitable.NextFrameAsync();done(Time.frameCount-frame);
        }
        private static async Awaitable CompatibilityFailure()
        {
            await Awaitable.NextFrameAsync();throw new InvalidOperationException("Expected compatibility exception");
        }
        private CombatEntity Target(int index) => round.enemies[index].GetComponent<CombatEntity>();
        private void Setup()
        {
            round.ResetRound();
            for(int i=0;i<round.enemies.Length;i++){round.enemies[i].enabled=false;Place(i,new Vector3(15+i*2,0,15));}
            Teleport(player,basis);combat.Submit(new CombatCommand{aimPoint=basis+Vector3.forward*20});Physics.SyncTransforms();
        }
        private void Place(int index,Vector3 delta) { Teleport(Target(index),basis+delta);Physics.SyncTransforms(); }
        private static void Teleport(CombatEntity entity,Vector3 position)
        {
            var motor=entity.GetComponent<CharacterController>();motor.enabled=false;entity.transform.SetPositionAndRotation(position,Quaternion.identity);motor.enabled=true;
        }
        private static bool Near(float a,float b,float epsilon=.05f) => Mathf.Abs(a-b)<epsilon;
        private void Verify(string name,bool passed,string details) {checks.Add(new Check{name=name,passed=passed,details=details});Debug.Log((passed?"PASS ":"FAIL ")+name+": "+details);}
        private void Finish()
        {
            if(finished)return;finished=true;
            bool passed=errors.Count==0 && checks.TrueForAll(c=>c.passed);
            var report=new Report{utc=DateTime.UtcNow.ToString("o"),unity=Application.unityVersion,sourceVersion="r.1.4.1.2_s",passed=passed,checks=checks,runtimeErrors=errors};
            Directory.CreateDirectory(Path.GetDirectoryName(reportPath));File.WriteAllText(reportPath,JsonUtility.ToJson(report,true));
            Debug.Log("BACKGROUND_TEST_COMPLETE passed="+passed+" checks="+checks.Count+" errors="+errors.Count);
            Application.Quit(passed?0:1);
        }
        private void Update() { if(!finished && Time.realtimeSinceStartup>100f){Verify("completion timeout",false,"Tests did not finish in 100 seconds");Finish();} }
        private void OnDestroy() {Application.logMessageReceived-=OnLog;}
    }
}
