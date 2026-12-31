using UnityEngine;
namespace MZXFake.Combat
{
    public sealed class IdentityProjectile : MonoBehaviour
    {
        private CombatEntity owner,target;
        private GameObject hit;
        private float damage,speed=1,travel,total,age;
        private Vector3 start,deviation;
        public void Initialize(CombatEntity source,CombatEntity victim,float amount,GameObject effect)
        {
            owner=source;target=victim;damage=amount;hit=effect;start=transform.position;total=Mathf.Max(.01f,Vector3.Distance(start,target.transform.position+Vector3.up*.8f));
            deviation=Random.insideUnitSphere*1.5f;deviation.y=Mathf.Abs(deviation.y);
            foreach(var p in GetComponentsInChildren<ParticleSystem>(true)){p.gameObject.SetActive(true);p.Play();}
        }
        private void Update()
        {
            if(owner==null || !owner.IsAlive || target==null || !target.IsAlive){Destroy(gameObject);return;}
            age+=Time.deltaTime;speed=Mathf.MoveTowards(speed,60,40*Time.deltaTime);travel+=speed*Time.deltaTime;
            float t=Mathf.Clamp01(travel/total);Vector3 end=target.transform.position+Vector3.up*.8f;
            transform.position=Vector3.Lerp(start,end,t)+Mathf.Sin(t*Mathf.PI)*deviation;
            if(t>=1 || age>4)
            {bool burning=(target.Elements?.FireStacks??0)>0;var catalog=owner.elementalCatalog;float amount=damage*(burning?1+(catalog?.identityOnFireAmp??1):1);target.Damage(amount,owner,CombatElement.Fire,catalog?.identityProcCoefficient??1,burning);if(hit!=null)CombatEffects.Spawn(hit,end,Quaternion.identity,2);Destroy(gameObject);}
        }
    }
}
