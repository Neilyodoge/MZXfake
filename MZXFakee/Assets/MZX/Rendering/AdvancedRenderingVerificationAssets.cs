using UnityEngine;
using MZXFake.Combat;
using MZXFake.Gameplay;
namespace MZXFake.Rendering
{
    public sealed class AdvancedRenderingVerificationAssets:ScriptableObject
    {
        public Material[] galaxies,entities;
        public ForestGameplayCatalog forest;
        public Shader depthProbe;
    }
}
