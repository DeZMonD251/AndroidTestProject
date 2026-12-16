using UnityEngine;

namespace Main.Games.Domino
{
    public sealed class DominoSettingsPanel : GameSettingsView
    {
        [SerializeField] private OptionSelector _mode;
        [SerializeField] private OptionSelector _target;
        [SerializeField] private OptionSelector _bots;
        [SerializeField] private OptionSelector _level;

        private void Awake()
        {
            _mode.Changed += index => DominoSettings.ModeIndex = index;
            _target.Changed += index => DominoSettings.TargetIndex = index;
            _bots.Changed += index => DominoSettings.BotsIndex = index;
            _level.Changed += index => DominoSettings.LevelIndex = index;
        }

        private void OnEnable()
        {
            _mode.Select(DominoSettings.ModeIndex, false);
            _target.Select(DominoSettings.TargetIndex, false);
            _bots.Select(DominoSettings.BotsIndex, false);
            _level.Select(DominoSettings.LevelIndex, false);
        }
    }
}
