using UnityEngine;
using System.Collections.Generic;

namespace MZXFake.Combat
{
    public sealed class CombatProjectile : MonoBehaviour
    {
        private struct EntityHit { public CombatEntity entity; public float distance; }
        private readonly List<EntityHit> entityHits = new List<EntityHit>();
        private readonly RaycastHit[] walls = new RaycastHit[128];
        private readonly HashSet<CombatEntity> damaged = new HashSet<CombatEntity>();
        private CombatEntity source;
        private GameObject hitEffect;
        private Vector3 velocity;
        private float damage, remainingDistance;
        private int remainingHits;
        public float collisionRadius = .85f;
        public bool collideTerrain=true,canHitFriendlies;
        public System.Action<CombatEntity,float> hitHandler;
        public AnimationCurve verticalCurve;
        private float previousVertical;
        public CombatElement element;
        public float procCoefficient=1;
        public bool critical;
        public MZXFake.Gameplay.GemCast gemCast;
        public float attackStrength;
        public float acceleration,targetSpeed;
        public System.Func<CombatEntity,float,float> damageProcessor;
        public System.Action<CombatEntity> onHit;
        public AnimationCurve horizontalCurve;
        private float totalDistance;
        private Vector3 origin;
        private float previousCurve;

        public void Initialize(CombatEntity owner, Vector3 direction, float speed,
            float range, float damageAmount, GameObject impact, int hitLimit = 1)
        {
            source = owner;
            velocity = direction.normalized * speed;
            remainingDistance = range;
            totalDistance=range;origin=transform.position;previousCurve=0;
            damage = damageAmount;
            hitEffect = impact;
            remainingHits = Mathf.Max(1, hitLimit);
            foreach (var collider in GetComponentsInChildren<Collider>()) collider.enabled = false;
            foreach (var particles in GetComponentsInChildren<ParticleSystem>(true))
            { particles.gameObject.SetActive(true); particles.Play(false); }
        }

        private void Update()
        {
            if (source == null || !source.IsAlive) { Destroy(gameObject); return; }
            Vector3 start = transform.position;
            Vector3 direction = velocity.normalized;
            if(acceleration>0)velocity=direction*Mathf.MoveTowards(velocity.magnitude,targetSpeed,acceleration*Time.deltaTime);
            float distance = Mathf.Min(velocity.magnitude * Time.deltaTime, remainingDistance);
            int wallCount = Physics.RaycastNonAlloc(start, direction, walls, distance, ~0, QueryTriggerInteraction.Ignore);
            float wallDistance = float.PositiveInfinity;
            for (int i = 0; collideTerrain && i < wallCount; i++)
                if (walls[i].collider.GetComponentInParent<CombatEntity>() == null)
                    wallDistance = Mathf.Min(wallDistance, walls[i].distance);
            float travel = Mathf.Min(distance, wallDistance);
            // Original entity collision uses the XZ plane; muzzle animation height is visual.
            entityHits.Clear();
            Vector2 planarStart = new Vector2(start.x, start.z);
            Vector2 planarDirection = new Vector2(direction.x, direction.z).normalized;
            foreach (var candidate in CombatEntity.Active)
            {
                if (candidate == null || candidate == source || !candidate.IsAlive || (!canHitFriendlies && candidate.faction == source.faction) || damaged.Contains(candidate)) continue;
                Vector2 delta = new Vector2(candidate.transform.position.x, candidate.transform.position.z) - planarStart;
                var motor = candidate.GetComponent<CharacterController>();
                float radius = collisionRadius + (motor == null ? .4f : motor.radius);
                float along = Vector2.Dot(delta, planarDirection);
                float perpendicularSq = delta.sqrMagnitude - along * along;
                if (perpendicularSq > radius * radius) continue;
                float halfChord = Mathf.Sqrt(Mathf.Max(0f, radius * radius - perpendicularSq));
                float first = Mathf.Max(0f, along - halfChord);
                if (along + halfChord < 0f || first > travel) continue;
                entityHits.Add(new EntityHit { entity = candidate, distance = first });
            }
            entityHits.Sort((a,b) => a.distance.CompareTo(b.distance));
            for (int i = 0; i < entityHits.Count; i++)
            {
                var entity = entityHits[i].entity;
                if (!damaged.Add(entity)) continue;
                if (hitEffect != null) CombatEffects.Spawn(hitEffect, entity.transform.position + Vector3.up * .7f, transform.rotation, 3f);
                float amount=damageProcessor==null?damage:damageProcessor(entity,damage);
                if(hitHandler!=null)hitHandler(entity,amount);else entity.Damage(amount, source,element,procCoefficient,critical,cast:gemCast,attackStrength:attackStrength);
                onHit?.Invoke(entity);
                if (--remainingHits <= 0) { Destroy(gameObject); return; }
            }
            transform.position = start + direction * travel;
            remainingDistance -= travel;
            if(horizontalCurve!=null && horizontalCurve.length>0)
            {float curve=horizontalCurve.Evaluate(1-remainingDistance/totalDistance);transform.position+=Vector3.Cross(Vector3.up,direction)*(curve-previousCurve);previousCurve=curve;}
            if(verticalCurve!=null && verticalCurve.length>0){float y=verticalCurve.Evaluate(1-remainingDistance/totalDistance);transform.position+=Vector3.up*(y-previousVertical);previousVertical=y;}
            if (remainingDistance <= 0f || wallDistance <= distance) Destroy(gameObject);
        }
    }
}
