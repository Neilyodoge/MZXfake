using UnityEngine;

namespace MZXFake.Gameplay
{
    public sealed class WorldRewardCatalog : ScriptableObject
    {
        public OriginalShrineVisual memoryShrine,gemShrine;
        public OriginalLootVisual memoryModel,gemModel;
        public float useDelay=.5f,focusDistance=3;
    }
}
