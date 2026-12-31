#if !UNITY_6000_0_OR_NEWER
using System;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;

namespace UnityEngine
{
    // Compatibility type for the Unity 6 async API used by the original game.
    [AsyncMethodBuilder(typeof(Awaitable.AwaitableAsyncMethodBuilder))]
    public sealed class Awaitable
    {
        private readonly Task task;
        internal Awaitable(Task task) { this.task = task; }
        public Awaiter GetAwaiter() => new Awaiter(task.GetAwaiter());
        public static Awaitable NextFrameAsync(CancellationToken token = default) => new Awaitable(AwaitableFramePump.NextFrame(token));

        public struct Awaiter : INotifyCompletion
        {
            private readonly TaskAwaiter inner;
            internal Awaiter(TaskAwaiter inner) { this.inner = inner; }
            public bool IsCompleted => inner.IsCompleted;
            public void GetResult() => inner.GetResult();
            public void OnCompleted(Action continuation) => inner.OnCompleted(continuation);
        }

        public struct AwaitableAsyncMethodBuilder
        {
            private AsyncTaskMethodBuilder inner;
            public static AwaitableAsyncMethodBuilder Create() => new AwaitableAsyncMethodBuilder { inner = AsyncTaskMethodBuilder.Create() };
            public Awaitable Task => new Awaitable(inner.Task);
            public void Start<T>(ref T stateMachine) where T : IAsyncStateMachine => inner.Start(ref stateMachine);
            public void SetStateMachine(IAsyncStateMachine stateMachine) => inner.SetStateMachine(stateMachine);
            public void SetResult() => inner.SetResult();
            public void SetException(Exception error) => inner.SetException(error);
            public void AwaitOnCompleted<TAwaiter,TState>(ref TAwaiter awaiter,ref TState stateMachine) where TAwaiter : INotifyCompletion where TState : IAsyncStateMachine => inner.AwaitOnCompleted(ref awaiter,ref stateMachine);
            public void AwaitUnsafeOnCompleted<TAwaiter,TState>(ref TAwaiter awaiter,ref TState stateMachine) where TAwaiter : ICriticalNotifyCompletion where TState : IAsyncStateMachine => inner.AwaitUnsafeOnCompleted(ref awaiter,ref stateMachine);
        }
    }
}
#endif
