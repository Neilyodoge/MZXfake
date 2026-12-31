using UnityEngine;
using MZXFake.Combat;
namespace MZXFake.Gameplay
{
    [RequireComponent(typeof(CombatEntity))]
    public sealed class ResourceStone : MonoBehaviour
    {
        public bool gold;
        public int amount;
        public float rotationSpeed;
        public GameObject model,deathEffect;
        private WorldEconomy economy;
        private WorldEconomy.StoneState state;
        private CombatEntity entity;
        public bool CanHit=>economy!=null && state!=null && economy.CanAct && !state.destroyed;
        public void Initialize(WorldEconomy provider,WorldEconomy.StoneState saved)
        {
            economy=provider;state=saved;entity=GetComponent<CombatEntity>();
            entity.ResetEntity();entity.RestoreResourceHealth(saved.hits);entity.HealthChanged+=Health;entity.Died+=Death;
        }
        private void Health(float value){state.hits=Mathf.CeilToInt(value);}
        private void Death(CombatEntity dead)
        {
            if(state.destroyed)return;state.destroyed=true;state.hits=0;
            model.SetActive(false);foreach(var light in GetComponentsInChildren<Light>(true))light.enabled=false;
            OriginalLootVisual.Play(deathEffect);economy.DropCurrency(gold,amount,transform.position);Destroy(gameObject,3);
        }
        private void Update(){if(model!=null && Time.deltaTime>0)model.transform.Rotate(Vector3.up,rotationSpeed*Time.deltaTime,Space.Self);}
        private void OnDestroy(){if(entity!=null){entity.HealthChanged-=Health;entity.Died-=Death;}}
    }
}
