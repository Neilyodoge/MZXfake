using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace MZXFake.Recovery
{
    // Replaces the video-bearing Intro scene while preserving its scene name and GUID.
    // No VideoPlayer, Timeline, subtitle database, video clip or render texture is loaded here.
    public sealed class VideoFreeIntro : MonoBehaviour
    {
        public string nextScene = "Title";
        IEnumerator Start()
        {
            yield return null;
            var operation = SceneManager.LoadSceneAsync(nextScene, LoadSceneMode.Single);
            if(operation == null) Debug.LogError("Video-free Intro could not load scene: " + nextScene);
        }
    }
}
