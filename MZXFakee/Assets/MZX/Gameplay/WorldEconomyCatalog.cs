using UnityEngine;
namespace MZXFake.Gameplay
{
    [System.Serializable] public sealed class OriginalPickupMotion
    {
        public float variationStrength,fixDirectionMaxSpeedRad,maxInitialVelocity,maxVelocity,velocityDeceleration,velocityAccelerationMax,velocityAccelerationMin,pickupDelay,attractionRange,pickupRange,yPosFromGround,timeoutMagnetTime;
        public bool enableTimeoutMagnet;
    }
    public sealed class WorldEconomyCatalog : ScriptableObject
    {
        public UpgradeWellVisual well;
        public ResourceStone goldStone,dustStone;
        public CurrencyPickup gold,dust;
        public Sprite wellMapIcon;
        public float wellRatio=.2f,focusDistance=3;
    }
}
