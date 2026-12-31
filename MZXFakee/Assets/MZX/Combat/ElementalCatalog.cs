using System;
using UnityEngine;

namespace MZXFake.Combat
{
    public enum CombatElement { None,Fire,Dark,Cold,Light }
    public enum ElementalVictimKind { Regular,Hero,Boss }
    [Serializable] public sealed class ElementalDefinition
    {
        public Sprite icon;
        public GameObject effect;
        public int maxStacks;
        public float duration,heroMultiplier=1,bossMultiplier=1;
    }
    public sealed class ElementalCatalog : ScriptableObject
    {
        public ElementalDefinition fire,dark,cold,light;
        public float fireInterval=.25f,fireBaseDamage=3.5f,fireAddedStackDamage=.3f,darkAmpPerStack=.05f;
        public float identityOnFireAmp=1,identityProcCoefficient=1;
        public float coldSlowPerStack=35,coldCripplePerStack=25,lightAmpPerStack=.05f;
        public ElementalDefinition Definition(CombatElement element)
        {switch(element){case CombatElement.Fire:return fire;case CombatElement.Dark:return dark;case CombatElement.Cold:return cold;case CombatElement.Light:return light;default:return null;}}
    }
}
