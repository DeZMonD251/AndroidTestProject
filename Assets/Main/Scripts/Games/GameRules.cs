using System;
using Core.SocketSystem;

namespace Main.Games
{
    public abstract class GameRules : BasicAttachable
    {
        public override Type RequiredEntityType => typeof(GameFlow);

        public event Action<GameResult> Finished;
        public event Action ExitRequested;

        public abstract bool CanResume { get; }

        public abstract void Begin();

        public abstract void Resume();

        public abstract void Abort();

        protected void Finish(GameResult result) => Finished?.Invoke(result);

        protected void RequestExit() => ExitRequested?.Invoke();
    }
}
