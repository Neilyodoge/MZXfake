using System;
using System.Linq;
using TMPro;
using UnityEngine;
using MZXFake.Combat;
using MZXFake.UI;
using MZXFake.Gameplay;

namespace MZXFake.World
{
    public sealed class WorldRun : MonoBehaviour
    {
        public OriginalRoomCatalog catalog;
        public PrototypeRound round;
        public OriginalWorldMap map;
        public TMP_Text statusText;
        public ForestEncounter encounter;
        public GameplayFlow flow;
        public string zoneId="Zone_Forest";
        public uint seed=1412;
        public OriginalRoomCatalog forestCatalog,snowCatalog;public ForestGameplayCatalog forestGameplay,snowGameplay;
        public int ZoneIndex {get;private set;}
        public string ZoneName=>zoneId=="Zone_SnowMountain"?"破碎雪山":"幽林";
        public bool HasNextZone=>zoneId=="Zone_Forest" && snowCatalog!=null && snowGameplay!=null;
        public WorldSession Session {get;private set;}
        public string CurrentRoomId {get;private set;}
        public GameObject CurrentEnvironment {get;private set;}
        public bool MapVisible=>map!=null && map.gameObject.activeSelf;
        public bool IsTransitioning {get;private set;}
        public bool UITravelPending {get;private set;}
        public float LastTravelCoverage {get;private set;}
        public OriginalRoomTransition roomTransition;
        public string LastError {get;private set;}
        private WorldNodeType roomType;
        private float savedTimeScale=1;
        private void Start(){RestartRun();flow?.Show(GameplayWindow.Title);}
        public void RestartRun()
        {
            if(forestCatalog!=null){catalog=forestCatalog;encounter.catalog=forestGameplay;zoneId="Zone_Forest";}ZoneIndex=0;flow?.difficulty?.StartRun(seed);flow?.RestartProgress();ShowMap(false);
            Session=new WorldSession(OriginalWorldDefinition.Load().Zone(zoneId).Settings(),seed);
            round.player.ResetEntity();round.player.GetComponent<LacertaCombat>().ResetCombat();Travel(0);
        }
        public bool AdvanceZone()
        {
            if(!HasNextZone || flow==null || !flow.RunCompleted || flow.bossRewards==null || !flow.bossRewards.ReadyToFinish || IsTransitioning || !round.player.IsAlive)return false;
            // Validate the entire new catalogue before consuming the current zone's state.
            var settings=OriginalWorldDefinition.Load().Zone("Zone_SnowMountain").Settings();
            foreach(var id in settings.startRooms.Concat(settings.bossRooms).Concat(settings.combatRooms).Concat(settings.shopRooms).Concat(settings.eventRooms))snowCatalog.Find(id);
            var next=new WorldSession(settings,seed,ZoneIndex+1);
            flow.economy.FlushPickups();flow.BeginZone();zoneId="Zone_SnowMountain";ZoneIndex++;
            Session=next;catalog=snowCatalog;encounter.catalog=snowGameplay;ShowMap(false);return Travel(0);
        }
        public bool CanTravel(int node)=>!UITravelPending && !IsTransitioning && flow?.bossRewards?.ExitLocked!=true && Session!=null && round.player.IsAlive && Session.CanTravel(node);
        // UI travel keeps the old room until the original transition has covered it.
        public bool RequestTravel(int node)
        {if(!CanTravel(node))return false;StartCoroutine(PresentTravel(node));return true;}
        private System.Collections.IEnumerator PresentTravel(int node)
        {
            UITravelPending=true;ShowMap(false);flow?.SyncControls();
            try
            {
                if(roomTransition!=null)yield return roomTransition.Cover(true);
                LastTravelCoverage=roomTransition!=null?roomTransition.Progress:1;UITravelPending=false;bool loaded=Travel(node);UITravelPending=true;flow?.SyncControls();
                if(roomTransition!=null)yield return roomTransition.Cover(false);
                if(!loaded)ShowMap(true);
            }
            finally{UITravelPending=false;roomTransition?.Cancel();flow?.SyncControls();}
        }
        public bool Travel(int node)
        {
            if(!CanTravel(node))return false;
            GameObject replacement=null;IsTransitioning=true;
            try
            {
                string roomId=Session.ResolveRoom(node);var art=catalog.Find(roomId);
                replacement=Instantiate(art.environment);replacement.name=roomId;
                flow?.economy?.FlushPickups();flow?.bossRewards?.ClearRoomTransient();
                if(CurrentEnvironment!=null){CurrentEnvironment.SetActive(false);Destroy(CurrentEnvironment);}
                foreach(var projectile in FindObjectsOfType<CombatProjectile>())Destroy(projectile.gameObject);
                CurrentEnvironment=replacement;CurrentRoomId=roomId;
                foreach(var terrain in replacement.GetComponentsInChildren<Terrain>(true))terrain.drawInstanced=false;
                Session.Enter(node);roomType=Session.Layout.nodes[node].type;
                var combat=round.player.GetComponent<LacertaCombat>();combat.CancelActions();round.player.ClearControl();round.player.GetComponent<OriginalIceShield>()?.Clear();foreach(var stars in FindObjectsOfType<OriginalStarfall>())Destroy(stars.gameObject);foreach(var star in FindObjectsOfType<OriginalStarProjectile>())Destroy(star.gameObject);round.player.Relocate(art.heroSpawn,art.heroRotation);
                if(art.cameraAngles!=null && art.cameraAngles.Length>0)
                {
                    int index=Session.CameraAngleIndex(node,art.cameraAngles.Length);var camera=Camera.main.GetComponent<PrototypeCamera>();
                    camera.offset=Quaternion.Euler(0,art.cameraAngles[index],0)*new Vector3(0,13,-9);
                    camera.ResetFollow();
                }
                if(roomType==WorldNodeType.Start || roomType==WorldNodeType.Merchant)Session.ClearCurrent();
                if(encounter!=null)encounter.EnterRoom(replacement.GetComponent<ForestRoomGameplay>(),Session.Cleared[node]);
                else foreach(var enemy in round.enemies)if(enemy!=null)enemy.gameObject.SetActive(false);
                flow?.RoomEntered();flow?.progression?.gemRuntime?.RoomEntered(node);UpdateExit();LastError=null;ShowMap(false);SetStatus();return true;
            }
            catch(Exception exception)
            {
                if(replacement!=null && replacement!=CurrentEnvironment)Destroy(replacement);
                LastError=exception.Message;Debug.LogException(exception);SetStatus();return false;
            }
            finally{IsTransitioning=false;}
        }
        public void CompleteRoom()
        {
            if(Session==null || Session.Cleared[Session.CurrentNode])return;
            Session.ClearCurrent();UpdateExit();flow?.RoomCleared();SetStatus();
        }
        public void SyncExits(){UpdateExit();}
        private void UpdateExit()
        {
            if(CurrentEnvironment==null)return;
            foreach(var t in CurrentEnvironment.GetComponentsInChildren<Transform>(true))
                if(t.name.Contains("Map_Rift_RoomExit"))t.gameObject.SetActive(Session.Cleared[Session.CurrentNode] && flow?.bossRewards?.ExitLocked!=true);
        }
        public void ShowMap(bool visible)
        {
            if(map==null)return;
            if(flow!=null){flow.SetMap(visible);return;}
            if(visible && !MapVisible){savedTimeScale=Time.timeScale;Time.timeScale=0;}
            else if(!visible && MapVisible)Time.timeScale=savedTimeScale;
            map.gameObject.SetActive(visible);if(visible && Session!=null)map.RefreshNodes();
            round.player.GetComponent<CombatInput>().enabled=!visible;
            if(visible)round.player.GetComponent<LacertaCombat>().Submit(default);
        }
        private void Update()
        {
            if(Session==null)return;
            if((flow==null || flow.HasStarted && flow.Window==GameplayWindow.None) && (Input.GetKeyDown(KeyCode.M)||Input.GetKeyDown(KeyCode.Tab)))ShowMap(!MapVisible);
            if(!round.player.IsAlive && MapVisible)ShowMap(false);
            SetStatus();
        }
        private void SetStatus()
        {
            if(statusText==null || Session==null)return;
            string message;
            if(flow?.bossRewards?.Hint!=null)message=flow.bossRewards.Hint;
            else if(flow!=null && flow.RunCompleted)message=ZoneName+"首领已击败 · E 继续梦境";
            else if(flow?.economy?.Hint!=null)message=flow.economy.Hint;
            else if(flow?.worldRewards?.Hint!=null && (!flow.worldRewards.Locked || flow.worldRewards.HasNearbyTarget))message=flow.worldRewards.Hint;
            else if(roomType==WorldNodeType.Merchant)message="E 商店 · M 地图";
            else if(Session.Cleared[Session.CurrentNode])message="出口已开放 · E / M 选择下一房间";
            else if(encounter!=null && encounter.Active)message="击败敌人 · 第 "+encounter.Wave+" / "+encounter.TotalWaves+" 波 · 剩余 "+round.EnemiesRemaining;
            else if(encounter!=null)message="进入前方战斗区 · 距离 "+Vector3.Distance(round.player.transform.position,encounter.NextObjective).ToString("0")+" 米";
            else message="探索当前房间";
            statusText.text=ZoneName+"  ·  "+(flow?.difficulty?.Active?.name??"沉睡")+"  ·  房间 "+(Session.CurrentNode+1)+"\n"+message+(LastError==null?"":"\n房间加载失败："+LastError);
        }
        private void OnDestroy(){roomTransition?.Cancel();if(MapVisible)Time.timeScale=savedTimeScale;}
    }
}

