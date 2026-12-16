using System;
using Core.SocketSystem;

namespace Main.Games
{
    public abstract class GameplayView : BasicAttachable
    {
        public override Type RequiredEntityType => typeof(GameShell);

        public abstract void Bind(GameRules rules);
    }
}
