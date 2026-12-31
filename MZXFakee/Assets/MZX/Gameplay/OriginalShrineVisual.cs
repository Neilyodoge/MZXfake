using UnityEngine;

namespace MZXFake.Gameplay
{
    public sealed class OriginalShrineVisual : MonoBehaviour
    {
        public GameObject available,unavailable,locked,unlockEffect,useEffect;
        public void SetState(bool isLocked,bool spent,bool animate=false)
        {
            available.SetActive(!spent);unavailable.SetActive(spent);locked.SetActive(isLocked && !spent);
            if(animate)OriginalLootVisual.Play(spent?useEffect:unlockEffect);
        }
    }
}
