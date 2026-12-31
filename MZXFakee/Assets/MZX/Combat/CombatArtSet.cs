using UnityEngine;

namespace MZXFake.Combat
{
    [CreateAssetMenu(menuName = "MZX/Original combat art")]
    public sealed class CombatArtSet : ScriptableObject
    {
        public GameObject model;
        public AnimationClip idle;
        public AnimationClip run;
        public AnimationClip[] runDirections;
        public AnimationClip cannonPrepare, cannonFire;
        public Vector2 cannonPrepareTrim = new Vector2(0f,.9333334f);
        public Vector2 cannonFireTrim = new Vector2(.07228459f,.6855806f);
        public AnimationClip attack;
        public AnimationClip dodge;
        public AnimationClip hit;
        public AnimationClip death;
        public int deathBehavior;
        public float deathDelay=.2f,deathDuration=1,deathSpeed=1;
        public bool goldDissolve;
        public GameObject deathEffect;
        public Vector2 attackTrim = new Vector2(0f, 1f);
        public Vector2 dodgeTrim = new Vector2(0f, 1f);
        public float attackAnimationDuration = 1f;
        public GameObject projectile;
        public GameObject burstProjectile;
        public GameObject muzzleFlash;
        public GameObject hitEffect;
        public GameObject handCannonEffect;
        public AudioClip gunshot;
        public string sourceVersion = "r.1.4.1.2_s";
        public string sourceAssetPath;
    }
}
