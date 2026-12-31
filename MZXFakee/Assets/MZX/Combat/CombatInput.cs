using UnityEngine;

namespace MZXFake.Combat
{
    [RequireComponent(typeof(LacertaCombat))]
    [DefaultExecutionOrder(-50)]
    public sealed class CombatInput : MonoBehaviour
    {
        public Camera viewCamera;
        private LacertaCombat combat;
        private Vector3 lastAim;

        private void Awake() { combat = GetComponent<LacertaCombat>(); lastAim = transform.position + transform.forward; }

        private void Update()
        {
            if (viewCamera == null) viewCamera = Camera.main;
            if (viewCamera == null) return;
            var ground = new Plane(Vector3.up, transform.position);
            Ray aimRay = viewCamera.ScreenPointToRay(Input.mousePosition);
            if (ground.Raycast(aimRay, out float distance)) lastAim = aimRay.GetPoint(distance);
            Vector3 forward = viewCamera.transform.forward;
            Vector3 right = viewCamera.transform.right;
            forward.y = right.y = 0f;
            forward.Normalize(); right.Normalize();
            combat.Submit(new CombatCommand
            {
                movement = forward * Input.GetAxisRaw("Vertical") + right * Input.GetAxisRaw("Horizontal"),
                aimPoint = lastAim,
                attack = Input.GetMouseButton(0),
                handCannon = Input.GetKeyDown(KeyCode.Q),
                burst = Input.GetKeyDown(KeyCode.R),
                memoryW = Input.GetKeyDown(KeyCode.Alpha1),
                memoryE = Input.GetKeyDown(KeyCode.Alpha2),
                dodge = Input.GetKeyDown(KeyCode.Space)
            });
        }
    }
}
