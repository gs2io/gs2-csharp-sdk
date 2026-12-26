#if !UNITY_2017_1_OR_NEWER
using System.Threading.Tasks;
#endif

namespace Gs2.Core.Net
{
    public class WebSocketSessionRequest : IGs2SessionRequest
    {
        public Gs2SessionTaskId TaskId { set; get; }
        public string Body { set; get; }

#if UNITY_2017_1_OR_NEWER
        // Unity checks the session once per frame instead.
        internal void Settle()
        {
        }
#else
        // Continuations run user code, so they must not run on the thread (and under the lock) that settles.
        private readonly TaskCompletionSource<bool> _settled =
            new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);

        internal Task Settled => this._settled.Task;

        internal void Settle() => this._settled.TrySetResult(true);
#endif
    }
}