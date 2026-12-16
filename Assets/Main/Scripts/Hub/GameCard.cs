using System;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;
using UnityEngine.UI;

namespace Main.Hub
{
    public sealed class GameCard : MonoBehaviour
    {
        [SerializeField] private Button _button;
        [SerializeField] private LocalizeStringEvent _title;
        [SerializeField] private RectTransform _iconRoot;

        public void Setup(LocalizedString title, RectTransform icon, Action onClick)
        {
            _title.StringReference = title;
            if (icon != null)
                Instantiate(icon, _iconRoot, false);
            _button.onClick.RemoveAllListeners();
            _button.onClick.AddListener(() => onClick());
        }
    }
}
