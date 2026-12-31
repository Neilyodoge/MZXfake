namespace MZXFake.Combat
{
    public sealed class SkillCharges
    {
        public int Available { get; private set; }
        private readonly int maximum;
        private float rechargeSeconds;
        private float remaining;
        public float RechargeRemaining => Available >= maximum ? 0f : System.Math.Max(0f, remaining);

        public SkillCharges(int maximumCharges, float rechargeTime)
        {
            maximum = maximumCharges;
            rechargeSeconds = rechargeTime;
            Available = maximum;
        }

        public bool TrySpend()
        {
            if (Available <= 0) return false;
            if (Available == maximum) remaining = rechargeSeconds;
            Available--;
            return true;
        }

        public void Tick(float deltaTime)
        {
            if (Available >= maximum || rechargeSeconds <= 0f) return;
            remaining -= deltaTime;
            while (remaining <= 0f && Available < maximum)
            {
                Available++;
                remaining += rechargeSeconds;
            }
        }

        public void ReduceRemainingRatio(float ratio){remaining*=1-System.Math.Clamp(ratio,0f,1f);Tick(0);}
        public void Reset() { Available = maximum; remaining = 0f; }
        public void SetRecharge(float duration) { rechargeSeconds=duration; }
    }
}
