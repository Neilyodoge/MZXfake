using UnityEngine;
namespace MZXFake.Combat
{
    public sealed class GemAllyBuff : MonoBehaviour
    {
        private float amount,expires;
        public float Multiplier=>1+(Time.time<expires?amount*.01f:0);
        public void Apply(float value,float duration){amount=value;expires=Time.time+duration;}
        public void Clear(){amount=expires=0;}
        private void OnDisable(){Clear();}
    }
}
