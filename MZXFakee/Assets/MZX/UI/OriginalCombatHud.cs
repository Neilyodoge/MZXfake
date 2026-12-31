using TMPro;
using UnityEngine;
using UnityEngine.UI;
using MZXFake.Combat;

namespace MZXFake.UI
{
    public sealed class OriginalCombatHud : MonoBehaviour
    {
        public CombatEntity player;
        public LacertaCombat combat;
        public PrototypeRound round;
        public Image healthFill, healthDelta;
        private Image healthShield,healthUp;
        private float healthDownVelocity,healthUpVelocity,shownHealth=1;
        private bool healthInitialized;
        private CombatEntity previousPlayer;
        private uint previousLifeRevision;
        public Image experienceFill,experienceDelta;
        private float shownExperience,experienceVelocity;
        public OriginalNumberLabel healthText;
        public TMP_Text levelText, attackText, abilityText, resultTitle, resultSubtitle;
        public GameObject resultView;
        public Button restartButton;
        public OriginalSkillHud[] skills;
        private float displayedHealth = 1f;
        public bool Bound => player != null && round != null && healthFill != null && healthText != null && resultView != null && restartButton != null;
        private void Awake()
        {
            if(restartButton!=null)restartButton.onClick.AddListener(Restart);
            var mask=healthFill?.transform.parent;
            healthShield=mask?.Find("Shield")?.GetComponent<Image>();healthUp=mask?.Find("UpDelta")?.GetComponent<Image>();
            if(mask!=null){var curse=mask.Find("Curse Overlay");if(curse!=null)curse.gameObject.SetActive(false);}
            experienceFill=transform.Find("Playing View/Hero InfoBar/Level/XP Bar/Fill Rect/Fill")?.GetComponent<Image>();
            experienceDelta=transform.Find("Playing View/Hero InfoBar/Level/XP Bar/Fill Rect/UpDeltaFill")?.GetComponent<Image>();
            foreach(var item in GetComponentsInChildren<Transform>(true))
                if(item.name=="Equip Gem Action Key")item.gameObject.SetActive(false);
        }
        private void OnDestroy() { if (restartButton != null) restartButton.onClick.RemoveListener(Restart); }
        public void Restart() { if (round != null) round.ResetRound(); RefreshNow(); }
        public void RefreshNow()
        {
            if (player == null) return;
            float maximum=OriginalBarValue.Maximum(player.Health,player.Shield,player.maxHealth);
            float ratio=Mathf.Clamp01(player.Health/maximum);
            if(!healthInitialized || previousPlayer!=player || previousLifeRevision!=player.LifeRevision)
            {
                healthInitialized=true;previousPlayer=player;previousLifeRevision=player.LifeRevision;
                displayedHealth=shownHealth=ratio;healthDownVelocity=healthUpVelocity=0;
            }
            shownHealth=ratio<shownHealth?ratio:Mathf.SmoothDamp(shownHealth,ratio,ref healthUpVelocity,.1f,float.PositiveInfinity,Time.unscaledDeltaTime);
            OriginalBarValue.Fill(healthFill,shownHealth);
            displayedHealth=Mathf.Max(shownHealth,Mathf.SmoothDamp(displayedHealth,shownHealth,ref healthDownVelocity,.1f,float.PositiveInfinity,Time.unscaledDeltaTime));
            OriginalBarValue.Delta(healthDelta,displayedHealth);
            if(healthUp!=null){healthUp.gameObject.SetActive(true);OriginalBarValue.Delta(healthUp,ratio);}
            if(healthShield!=null){healthShield.gameObject.SetActive(player.Shield>.01f);OriginalBarValue.Delta(healthShield,player.Shield>.01f?(player.Health+player.Shield)/maximum:0);}
            if(healthText!=null)healthText.Text=Mathf.RoundToInt(player.Health)+(player.Shield>.01f?" + "+Mathf.RoundToInt(player.Shield):"")+" / "+Mathf.RoundToInt(player.maxHealth);
            if (levelText != null) levelText.text = (round.worldRun!=null && round.worldRun.flow!=null?round.worldRun.flow.Level:1).ToString();
            float exp=round?.worldRun?.flow?.ExperienceFill??0;
            if(exp<shownExperience){shownExperience=exp;experienceVelocity=0;}
            else shownExperience=Mathf.SmoothDamp(shownExperience,exp,ref experienceVelocity,.1f,float.PositiveInfinity,Time.deltaTime);
            if(experienceFill!=null)experienceFill.fillAmount=shownExperience;
            if(experienceDelta!=null){experienceDelta.fillAmount=1;experienceDelta.transform.localScale=new Vector3(exp,1,1);}
            if (attackText != null) attackText.text = Mathf.RoundToInt(combat.attackDamage).ToString();
            if (abilityText != null) abilityText.text = Mathf.RoundToInt(combat.abilityPower).ToString();
            bool complete = round != null && round.Outcome != "Fighting" && (round.worldRun==null || round.Outcome=="Defeat");
            if (resultView != null) resultView.SetActive(complete);
            if (complete)
            {
                if (resultTitle != null) resultTitle.text = round.Outcome == "Victory" ? "战斗胜利" : "梦境破碎";
                if (resultSubtitle != null) resultSubtitle.text = round.worldRun==null?"重新开始这场战斗":"重新开始当前梦境";
            }
        }
        private void LateUpdate() => RefreshNow();
    }
}
