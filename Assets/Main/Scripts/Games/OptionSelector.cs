using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Main.Games
{
    public sealed class OptionSelector : MonoBehaviour
    {
        [SerializeField] private Button[] _options;

        private TMP_Text[] _labels;
        private bool _initialized;

        public event Action<int> Changed;

        public int Index { get; private set; }

        private void Awake() => Initialize();

        public void Select(int index, bool notify)
        {
            Initialize();
            Index = Mathf.Clamp(index, 0, _options.Length - 1);
            for (int i = 0; i < _options.Length; i++)
            {
                bool selected = i == Index;
                _options[i].image.color = selected ? Palette.Ink : Palette.Surface;
                _labels[i].color = selected ? Palette.Surface : Palette.Ink;
            }
            if (notify)
                Changed?.Invoke(Index);
        }

        private void Initialize()
        {
            if (_initialized)
                return;
            _initialized = true;
            _labels = new TMP_Text[_options.Length];
            for (int i = 0; i < _options.Length; i++)
            {
                int index = i;
                _labels[i] = _options[i].GetComponentInChildren<TMP_Text>(true);
                _options[i].onClick.AddListener(() => Select(index, true));
            }
        }
    }
}
