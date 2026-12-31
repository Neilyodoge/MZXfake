using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using MZXFake.World;
using MZXFake.UI;
namespace MZXFake.Editor
{
    public static class PlaytestFixSetup
    {
        public static string Configure()
        {
            var run=Object.FindObjectOfType<WorldRun>();
            if(run!=null)
            {
                var motion=run.GetComponent<OriginalRoomTransition>()??run.gameObject.AddComponent<OriginalRoomTransition>();run.roomTransition=motion;
                motion.backdrop=AssetDatabase.LoadAssetAtPath<Sprite>(AssetDatabase.GUIDToAssetPath("71152bf1e9e3e9e43acd17e452c76b00"));
                motion.glowSource=AssetDatabase.LoadAssetAtPath<Material>(AssetDatabase.GUIDToAssetPath("55f96d12a51a57c4e843883c584f69b5"));
                motion.blackSource=AssetDatabase.LoadAssetAtPath<Material>(AssetDatabase.GUIDToAssetPath("4f465262817463c47846369b7ec99ebd"));
                foreach(var mat in new[]{motion.glowSource,motion.blackSource})
                {mat.shader=Shader.Find("AllIn1SpriteShader/AllIn1SpriteShaderUiMask (SoftMaskable)");mat.SetFloat("_MZXUI_ALPHAROUND",1);if(mat.shaderKeywords.Contains("GLOW_ON"))mat.SetFloat("_MZXUI_GLOW",1);EditorUtility.SetDirty(mat);}
            }
            var hud=Object.FindObjectOfType<OriginalCombatHud>(true);
            foreach(var bar in Object.FindObjectsOfType<OriginalWorldHealthBar>(true))
            {var ticks=bar.transform.Find("Bar (Health)/UI_TickedBar");if(ticks!=null)ticks.gameObject.SetActive(true);}
            EditorSceneManager.MarkSceneDirty(hud.gameObject.scene);EditorSceneManager.SaveScene(hud.gameObject.scene);AssetDatabase.SaveAssets();return "Playtest fixes configured in "+hud.gameObject.scene.name;
        }
    }
}
