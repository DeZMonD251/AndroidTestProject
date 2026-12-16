using System;
using Core.SocketSystem;
using Core.StateMachine;
using UnityEngine;

namespace Main.Games
{
    public sealed class GameFlow : BasicAttachable
    {
        [Socket(SocketKind.Prefab, Nullable = false, Attach = nameof(AttachRules))]
        [SerializeField] private GameRules _rules;

        private readonly StateMachine<GameState> _fsm = new();
        private bool _initialized;

        public override Type RequiredEntityType => typeof(MiniGameRoot);

        public event Action<GameState> StateChanged;
        public event Action Exited;

        public GameRules Rules => _rules;
        public GameState State => _fsm.CurrentState;
        public GameResult Result { get; private set; }

        private void OnDestroy()
        {
            Time.timeScale = 1f;
            if (!_rules)
                return;
            _rules.Finished -= OnFinished;
            _rules.ExitRequested -= OnExitRequested;
        }

        public void Initialize()
        {
            if (_initialized)
                return;
            _initialized = true;
            _fsm.Configure(GameState.Pause)
                .OnTo(() => Time.timeScale = 0f)
                .OnFrom(() => Time.timeScale = 1f);
            _fsm.StateChanged += (_, state) => StateChanged?.Invoke(state);
            _rules.Finished += OnFinished;
            _rules.ExitRequested += OnExitRequested;
            _fsm.SetInitialState(GameState.Menu);
        }

        public void Begin()
        {
            if (State != GameState.Menu && State != GameState.Result)
                return;
            _fsm.ChangeState(GameState.Play);
            _rules.Begin();
        }

        public void Continue()
        {
            if (State != GameState.Menu || !_rules.CanResume)
                return;
            _fsm.ChangeState(GameState.Play);
            _rules.Resume();
        }

        public void OpenSettings() => Switch(GameState.Menu, GameState.Settings);

        public void CloseSettings() => Switch(GameState.Settings, GameState.Menu);

        public void Pause() => Switch(GameState.Play, GameState.Pause);

        public void Resume() => Switch(GameState.Pause, GameState.Play);

        public void ToMenu() => Switch(GameState.Result, GameState.Menu);

        public void Quit()
        {
            if (State != GameState.Pause)
                return;
            _rules.Abort();
            _fsm.ChangeState(GameState.Menu);
        }

        public void Exit()
        {
            if (State == GameState.Menu)
                Exited?.Invoke();
        }

        public void Back()
        {
            switch (State)
            {
                case GameState.Menu:
                    Exit();
                    break;
                case GameState.Settings:
                    CloseSettings();
                    break;
                case GameState.Play:
                    Pause();
                    break;
                case GameState.Pause:
                    Resume();
                    break;
                case GameState.Result:
                    ToMenu();
                    break;
            }
        }

        public override void OnRecomposite()
        {
            if (_rules)
                _rules.OnRecomposite();
        }

        protected override void OnActivate()
        {
            if (_rules)
                _rules.Activate();
        }

        protected override void OnDeactivate()
        {
            if (_rules)
                _rules.Deactivate();
        }

        private void Switch(GameState from, GameState to)
        {
            if (State == from)
                _fsm.ChangeState(to);
        }

        private void OnFinished(GameResult result)
        {
            if (State != GameState.Play)
                return;
            Result = result;
            _fsm.ChangeState(GameState.Result);
        }

        private void OnExitRequested()
        {
            if (State != GameState.Play)
                return;
            _rules.Abort();
            _fsm.ChangeState(GameState.Menu);
        }

        private void AttachRules(GameRules rules) => rules.AttachInternal(this, this);
    }
}
