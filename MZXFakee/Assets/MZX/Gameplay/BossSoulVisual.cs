using UnityEngine;
namespace MZXFake.Gameplay
{
    public sealed class BossSoulVisual : MonoBehaviour
    {
        public GameObject available,unavailable,use,explode;
        public void Ready(){unavailable.SetActive(false);OriginalLootVisual.Play(available);}
        public void Explode(){available.SetActive(false);unavailable.SetActive(false);OriginalLootVisual.Play(use);OriginalLootVisual.Play(explode);}
    }
}
