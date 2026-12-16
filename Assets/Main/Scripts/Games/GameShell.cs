using System;
using Core.SocketSystem;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.UI;

namespace Main.Games
{
    public sealed class GameShell : BasicAttachable
    {
        [Socket(SocketKind.Prefab, Nullable = false, Attach = nameof(AttachGameplay))]
        [SerializeField] private GameplayView _gameplay;

        [Socket(SocketKind.Prefab, Attach = nameof(AttachSettings))]
        [SerializeField] private GameSettingsView _settings;

        [SerializeField] private GameObject _menuPanel;
        [SerializeField] private GameObject _settingsPanel;
        [SerializeField] private GameObject _playPanel;
        [SerializeField] private GameObject _pausePanel;
        [SerializeField] private GameObject _resultPanel;

        [SerializeField] private Button _startButton;
        [SerializeField] private Button _continueButton;
        [SerializeField] private Button _settingsButton;
        [SerializeField] private Button _exitButton;
        [SerializeField] private Button _settingsDoneButton;
        [SerializeField] private Button _pauseButton;
        [SerializeField] private Button _resumeButton;
        [SerializeField] private Button _quitButton;
        [SerializeField] private Button _replayButton;
        [SerializeField] private Button _menuButton;

        [SerializeField] private TMP_Text _resultTitle;
        [SerializeField] private TMP_Text _resultText;
        [SerializeField] private VictoryEffect _victory;
        [SerializeField] private LocalizedString _winTitle = new();
        [SerializeField] private LocalizedString _loseTitle = new();
        [SerializeField] private LocalizedString _drawTitle = new();

        private GameFlow _flow;

        public override Type RequiredEntityType => typeof(MiniGameRoot);

        private void OnDestroy()
        {
            if (_flow)
                _flow.StateChanged -= Show;
        }

        public void Bind(GameFlow flow)
        {
            _flow = flow;
            _startButton.onClick.AddListener(flow.Begin);
            _continueButton.onClick.AddListener(flow.Continue);
            _settingsButton.onClick.AddListener(flow.OpenSettings);
            _exitButton.onClick.AddListener(flow.Exit);
            _settingsDoneButton.onClick.AddListener(flow.CloseSettings);
            _pauseButton.onClick.AddListener(flow.Pause);
            _resumeButton.onClick.AddListener(flow.Resume);
            _quitButton.onClick.AddListener(flow.Quit);
            _replayButton.onClick.AddListener(flow.Begin);
            _menuButton.onClick.AddListener(flow.ToMenu);
            flow.StateChanged += Show;
            _gameplay.Bind(flow.Rules);
            Show(flow.State);
        }

        public override void OnRecomposite()
        {
            if (_gameplay)
                _gameplay.OnRecomposite();
            if (_settings)
                _settings.OnRecomposite();
        }

        protected override void OnActivate()
        {
            if (_gameplay)
                _gameplay.Activate();
            if (_settings)
                _settings.Activate();
        }

        protected override void OnDeactivate()
        {
            if (_gameplay)
                _gameplay.Deactivate();
            if (_settings)
                _settings.Deactivate();
        }

        private void Show(GameState state)
        {
            _menuPanel.SetActive(state == GameState.Menu || state == GameState.Settings);
            _continueButton.gameObject.SetActive(state == GameState.Menu && _flow.Rules.CanResume);
            _settingsPanel.SetActive(state == GameState.Settings);
            _playPanel.SetActive(state == GameState.Play || state == GameState.Pause);
            _pausePanel.SetActive(state == GameState.Pause);
            _resultPanel.SetActive(state == GameState.Result);
            if (state == GameState.Result)
                ShowResult(_flow.Result);
        }

        private void ShowResult(GameResult result)
        {
            LocalizedString title = result.Outcome switch
            {
                GameOutcome.Win => _winTitle,
                GameOutcome.Draw => _drawTitle,
                _ => _loseTitle,
            };
            _resultTitle.text = title.GetLocalizedString();
            _resultText.text = result.Summary;
            _victory.Play(result.Outcome == GameOutcome.Win);
        }

        private void AttachGameplay(GameplayView gameplay) => gameplay.AttachInternal(this, this);

        private void AttachSettings(GameSettingsView settings) => settings.AttachInternal(this, this);
    }
}
