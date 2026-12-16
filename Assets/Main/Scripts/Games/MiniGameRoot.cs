using Core.SocketSystem;
using Main.App;
using UnityEngine;

namespace Main.Games
{
    public sealed class MiniGameRoot : AppScreen, IRecompositable
    {
        [Socket(SocketKind.Prefab, Nullable = false, Attach = nameof(AttachShell))]
        [SerializeField] private GameShell _shell;

        [Socket(SocketKind.Prefab, Nullable = false, Attach = nameof(AttachFlow))]
        [SerializeField] private GameFlow _flow;

        private void Awake()
        {
            _flow.Initialize();
            _shell.Bind(_flow);
            _flow.Exited += RequestClose;
        }

        private void OnEnable()
        {
            if (_shell) _shell.Activate();
            if (_flow) _flow.Activate();
        }

        private void OnDisable()
        {
            if (_shell) _shell.Deactivate();
            if (_flow) _flow.Deactivate();
        }

        public override void Back() => _flow.Back();

        public void OnRecomposite()
        {
            if (_shell) _shell.OnRecomposite();
            if (_flow) _flow.OnRecomposite();
        }

        private void AttachShell(GameShell shell) => shell.AttachInternal(this, this);

        private void AttachFlow(GameFlow flow) => flow.AttachInternal(this, this);
    }
}
