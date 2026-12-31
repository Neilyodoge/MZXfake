using UnityEngine;

namespace MZXFake.Combat
{
    [RequireComponent(typeof(CombatEntity), typeof(CharacterController))]
    public sealed class PrototypeEnemy : MonoBehaviour
    {
        public CombatEntity target;
        public float movementSpeed = 5.35f;
        public float attackRange = 1.6f;
        public float attackDamage = 36f;
        public float attackInterval = 2.5f;
        public float attackWindup = 0.5f;

        private CombatEntity entity;
        private CharacterController motor;
        private float nextAttack, impactAt;
        private bool preparing;
        private float verticalVelocity;

        private void Awake() { entity = GetComponent<CombatEntity>(); motor = GetComponent<CharacterController>(); }

        private void Update()
        {
            if (!entity.IsAlive || target == null || !target.IsAlive || entity.IsStunned || Time.time < entity.KnockedUntil)
            {
                preparing = false;
                if (entity.visuals != null) entity.visuals.locomotion = 0f;
                return;
            }
            var offset = target.transform.position - transform.position;
            offset.y = 0f;
            if (offset.sqrMagnitude > 0.01f) transform.rotation = Quaternion.LookRotation(offset);
            float speed = !preparing && offset.magnitude > attackRange ? movementSpeed : 0f;
            motor.Move(offset.normalized * (speed * Time.deltaTime));
            verticalVelocity = motor.isGrounded ? -2f : verticalVelocity - 20f * Time.deltaTime;
            motor.Move(Vector3.up * (verticalVelocity * Time.deltaTime));
            if (entity.visuals != null) entity.visuals.locomotion = speed > 0f ? 1f : 0f;
            if (preparing && Time.time >= impactAt)
            {
                if (offset.magnitude <= attackRange + 0.25f) target.Damage(attackDamage, entity);
                preparing = false;
            }
            if (!preparing && Time.time >= nextAttack && offset.magnitude <= attackRange)
            {
                preparing = true;
                impactAt = Time.time + attackWindup;
                nextAttack = Time.time + attackInterval;
                if (entity.visuals != null) entity.visuals.PlayAttack();
            }
        }

        public void ResetCombat() { nextAttack = impactAt = verticalVelocity = 0f; preparing = false; }
    }
}
