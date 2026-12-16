using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Localization;

namespace Main.Hub
{
    [CreateAssetMenu(fileName = "GameCatalog", menuName = "Configs/GameCatalog")]
    public sealed class GameCatalog : ScriptableObject
    {
        [SerializeField] private GameEntry[] _games = Array.Empty<GameEntry>();

        public IReadOnlyList<GameEntry> Games => _games;
    }

    [Serializable]
    public sealed class GameEntry
    {
        public LocalizedString Title = new();
        public AssetReferenceGameObject Prefab;
        public RectTransform Icon;
    }
}
