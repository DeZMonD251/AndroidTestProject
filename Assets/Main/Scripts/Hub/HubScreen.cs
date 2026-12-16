using System;
using Main.App;
using UnityEngine;

namespace Main.Hub
{
    public sealed class HubScreen : AppScreen
    {
        [SerializeField] private GameCatalog _catalog;
        [SerializeField] private GameCard _cardPrefab;
        [SerializeField] private RectTransform _cardContainer;

        public event Action<GameEntry> GameSelected;

        private void Awake()
        {
            foreach (GameEntry entry in _catalog.Games)
            {
                if (entry.Prefab == null || !entry.Prefab.RuntimeKeyIsValid())
                    continue;
                GameCard card = Instantiate(_cardPrefab, _cardContainer);
                card.Setup(entry.Title, entry.Icon, () => GameSelected?.Invoke(entry));
            }
        }

        public override void Back() => RequestClose();
    }
}
