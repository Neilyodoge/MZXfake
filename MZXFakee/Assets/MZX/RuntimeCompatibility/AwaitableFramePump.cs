#if !UNITY_6000_0_OR_NEWER
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace UnityEngine
{
    public sealed class AwaitableFramePump : MonoBehaviour
    {
        private sealed class Request
        {
            public int frame;
            public TaskCompletionSource<bool> completion;
            public CancellationTokenRegistration registration;
        }
        private static AwaitableFramePump instance;
        private readonly List<Request> pending = new List<Request>();
        internal static Task NextFrame(CancellationToken token)
        {
            if (token.IsCancellationRequested) return Task.FromCanceled(token);
            if (instance == null)
            {
                var root = new GameObject("Unity2022 Awaitable compatibility");
                DontDestroyOnLoad(root);
                instance = root.AddComponent<AwaitableFramePump>();
            }
            var request = new Request { frame = Time.frameCount + 1, completion = new TaskCompletionSource<bool>() };
            if (token.CanBeCanceled) request.registration = token.Register(() => request.completion.TrySetCanceled());
            instance.pending.Add(request);
            return request.completion.Task;
        }
        private void Update()
        {
            // Remove before completing: the continuation can enqueue another frame.
            for (int i = pending.Count - 1; i >= 0; i--)
            {
                var request = pending[i];
                if (Time.frameCount < request.frame && !request.completion.Task.IsCompleted) continue;
                pending.RemoveAt(i);request.registration.Dispose();request.completion.TrySetResult(true);
            }
        }
        private void OnDestroy()
        {
            foreach (var request in pending) { request.registration.Dispose();request.completion.TrySetCanceled(); }
            pending.Clear();if (instance == this) instance = null;
        }
    }
}
#endif
