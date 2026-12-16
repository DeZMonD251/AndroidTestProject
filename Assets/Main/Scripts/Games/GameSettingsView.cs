using System;
using Core.SocketSystem;

namespace Main.Games
{
    public abstract class GameSettingsView : BasicAttachable
    {
        public override Type RequiredEntityType => typeof(GameShell);
    }
}
