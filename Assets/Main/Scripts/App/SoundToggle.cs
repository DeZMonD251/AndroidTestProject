using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.UI;

namespace Main.App
{
    public sealed class SoundToggle : MonoBehaviour
    {
        [SerializeField] private Button _button;
        [SerializeField] private Image _icon;
        [SerializeField] private TMP_Text _label;
        [SerializeField] private Sprite _onSprite;
        [SerializeField] private Sprite _offSprite;
        [SerializeField] private LocalizedString _onText = new();
        [SerializeField] private LocalizedString _offText = new();

        private void Awake() => _button.onClick.AddListener(Toggle);

        private void OnEnable() => Refresh();

        private void Toggle()
        {
            AppSettings.SoundOn = !AppSettings.SoundOn;
            Refresh();
        }

        private void Refresh()
        {
            bool on = AppSettings.SoundOn;
            _icon.sprite = on ? _onSprite : _offSprite;
            _label.text = (on ? _onText : _offText).GetLocalizedString();
        }
    }
}
