using System;
using UnityEngine;
using UnityEngine.UI;

namespace Main.Games.Domino
{
    public sealed class DominoTileView : MonoBehaviour
    {
        private static readonly int[][] PIP_CELLS =
        {
            Array.Empty<int>(),
            new[] { 4 },
            new[] { 0, 8 },
            new[] { 0, 4, 8 },
            new[] { 0, 2, 6, 8 },
            new[] { 0, 2, 4, 6, 8 },
            new[] { 0, 2, 3, 5, 6, 8 },
        };

        [SerializeField] private Image _face;
        [SerializeField] private Button _button;
        [SerializeField] private GameObject _highlight;
        [SerializeField] private Sprite _frontSprite;
        [SerializeField] private Sprite _backSprite;
        [SerializeField] private Image[] _firstPips;
        [SerializeField] private Image[] _secondPips;
        [SerializeField] private Color _dimColor = new(0.45f, 0.45f, 0.45f, 0.6f);

        public event Action<DominoTileView> Clicked;

        public Tile Tile { get; private set; }
        public RectTransform Rect => (RectTransform)transform;

        private void Awake() => _button.onClick.AddListener(() => Clicked?.Invoke(this));

        public void Show(Tile tile, int first)
        {
            Tile = tile;
            _face.sprite = _frontSprite;
            SetPips(_firstPips, first);
            SetPips(_secondPips, tile.Other(first));
        }

        public void ShowBack()
        {
            _face.sprite = _backSprite;
            _highlight.SetActive(false);
            SetPips(_firstPips, 0);
            SetPips(_secondPips, 0);
        }

        public void SetDimmed(bool dimmed) => _face.color = dimmed ? _dimColor : Color.white;

        public void SetSelected(bool selected) => _highlight.SetActive(selected);

        public void SetInteractable(bool interactable)
        {
            _button.interactable = interactable;
            _face.raycastTarget = interactable;
        }

        private static void SetPips(Image[] pips, int value)
        {
            for (int i = 0; i < pips.Length; i++)
                pips[i].enabled = false;
            foreach (int cell in PIP_CELLS[value])
                pips[cell].enabled = true;
        }
    }
}
