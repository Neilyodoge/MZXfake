using UnityEngine;

namespace MZXFake.Combat
{
    public static class CombatEffects
    {
        public static GameObject Spawn(GameObject prefab, Vector3 position, Quaternion rotation, float lifetime)
        {
            var effect = Object.Instantiate(prefab, position, rotation);
            foreach (var particles in effect.GetComponentsInChildren<ParticleSystem>(true))
            {
                particles.gameObject.SetActive(true);
                particles.Play(false);
            }
            Object.Destroy(effect, lifetime);
            return effect;
        }
    }
}
