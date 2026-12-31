using TMPro;
using UnityEngine;
using UnityEngine.UI;
using MZXFake.Combat;

namespace MZXFake.UI
{
    public sealed class OriginalSkillHud : MonoBehaviour
    {
        public LacertaCombat combat;
        public int skillType;
        public Image icon, cooldownFill, chargesFill;
        public OriginalNumberLabel cooldownText;
        public TMP_Text chargesText;
        public GameObject multipleCharges;
        public bool Bound => combat != null && icon != null && cooldownFill != null && cooldownText != null;
        public void RefreshNow()
        {
            if (combat == null) return;
            if(skillType==1 || skillType==2 || skillType==4)
            {
                var p=combat.progression;if(p==null)return;
                bool identity=skillType==4;var item=identity?null:p.Equipped(skillType);
                if(icon!=null){icon.sprite=identity?p.catalog.identityIcon:p.Icon(item);icon.color=Color.white;icon.enabled=identity || item!=null;}
                var background=transform.Find("Background")?.GetComponent<Image>();
                if(background!=null)background.color=identity || item!=null?Color.white:new Color(.145f,.188f,.247f,1);
                var hysteria=combat.Hysteria;bool status=!identity && hysteria?.BlocksAbilities==true && hysteria.Socket==skillType;
                float remain=status?hysteria.Remaining:identity?0:p.Remaining(skillType);
                if(cooldownFill!=null)cooldownFill.fillAmount=identity?(combat.BasicAttackCount%4)/4f:item==null?0:Mathf.Clamp01(remain/(status?hysteria.TimerDuration:p.Duration(skillType)));
                if(cooldownText!=null)cooldownText.Text=remain>0?Mathf.CeilToInt(remain).ToString():"";
                int maximum=identity || item==null?1:p.MaxCharges(skillType);int available=identity || item==null?1:p.Charges(skillType);
                if(multipleCharges!=null)multipleCharges.SetActive(maximum>1);
                if(chargesText!=null)chargesText.text=available.ToString();
                if(chargesFill!=null)chargesFill.fillAmount=maximum<=1?0:available>=maximum?1:1-Mathf.Clamp01(p.RechargeRemaining(skillType)/p.Duration(skillType));
                return;
            }
            int charges = skillType == 3 ? combat.BurstCharges : skillType == 5 ? combat.DodgeCharges : combat.HandCannonCooldownRemaining > 0f ? 0 : 1;
            int max = skillType == 3 ? 3 : skillType == 5 ? 2 : 1;
            float seconds = skillType == 3 ? combat.BurstRechargeRemaining : skillType == 5 ? combat.DodgeRechargeRemaining : combat.HandCannonCooldownRemaining;
            float duration = skillType == 3 ? combat.BurstDuration : skillType == 5 ? combat.dodgeCooldown : combat.CannonDuration;
            if (cooldownFill != null) cooldownFill.fillAmount = charges > 0 ? 0f : Mathf.Clamp01(seconds / duration);
            if (cooldownText != null) cooldownText.Text = charges > 0 ? "" : Mathf.CeilToInt(seconds).ToString();
            if (multipleCharges != null) multipleCharges.SetActive(max > 1);
            if (chargesText != null) chargesText.text = charges.ToString();
            if (chargesFill != null) chargesFill.fillAmount = charges == max ? 1f : 1f - Mathf.Clamp01(seconds / duration);
            if (icon != null) icon.color = charges > 0 ? Color.white : new Color(.45f,.45f,.45f,1f);
        }
        private void LateUpdate() => RefreshNow();
    }
}
