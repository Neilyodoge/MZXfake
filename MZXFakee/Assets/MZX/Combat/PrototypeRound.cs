using UnityEngine;

namespace MZXFake.Combat
{
    public sealed class PrototypeRound : MonoBehaviour
    {
        public MZXFake.World.WorldRun worldRun;
        public CombatEntity player;
        public PrototypeEnemy[] enemies;
        [SerializeField] private int enemiesRemaining;
        [SerializeField] private string outcome = "Fighting";
        public string Outcome => outcome;
        public int EnemiesRemaining => enemiesRemaining;

        private void Update()
        {
            enemiesRemaining = 0;
            foreach (var enemy in enemies)
                if (enemy != null && enemy.gameObject.activeInHierarchy && enemy.GetComponent<CombatEntity>().IsAlive) enemiesRemaining++;
            outcome = !player.IsAlive ? "Defeat" : enemiesRemaining == 0 ? "Victory" : "Fighting";
            if (Input.GetKeyDown(KeyCode.F5)) ResetRound();
        }

        public void ResetRound()
        {
            if(worldRun!=null){worldRun.RestartRun();return;}
            foreach (var projectile in FindObjectsOfType<CombatProjectile>()) Destroy(projectile.gameObject);
            player.ResetEntity();
            player.GetComponent<LacertaCombat>().ResetCombat();
            foreach (var enemy in enemies)
            {
                if (enemy == null) continue;
                enemy.GetComponent<CombatEntity>().ResetEntity();
                enemy.ResetCombat();
            }
        }
    }
}
