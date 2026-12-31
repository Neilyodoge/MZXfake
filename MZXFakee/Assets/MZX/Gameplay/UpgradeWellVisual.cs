using UnityEngine;
namespace MZXFake.Gameplay
{
    public sealed class UpgradeWellVisual : MonoBehaviour
    {
        public GameObject openEffect,upgradeEffect;
        public void Open()=>OriginalLootVisual.Play(openEffect);
        public void Upgrade()=>OriginalLootVisual.Play(upgradeEffect);
    }
}
