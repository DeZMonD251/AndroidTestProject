using System;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Main.Games.Domino
{
    public sealed class DominoHandView : MonoBehaviour
    {
        private const float REVEAL_TIME = 0.15f;

        [SerializeField] private RectTransform _container;
        [SerializeField] private DominoTileView _tilePrefab;

        private readonly List<DominoTileView> _views = new();
        private DominoTileView _selected;
        private Tile? _revealing;

        public event Action<Tile> Selected;
        public event Action Deselected;

        public bool HasSelection => _selected;
        public Tile SelectedTile => _selected ? _selected.Tile : default;

        public void Refresh(IReadOnlyList<Tile> hand)
        {
            Tile? keep = _selected ? _selected.Tile : null;
            _selected = null;
            for (int i = 0; i < hand.Count; i++)
            {
                DominoTileView view = Rent(i);
                view.Show(hand[i], hand[i].High);
                if (_revealing != hand[i])
                {
                    view.transform.DOKill();
                    view.transform.localScale = Vector3.one;
                }
                view.SetSelected(false);
                if (keep.HasValue && keep.Value == hand[i])
                    Select(view, false);
            }
            for (int i = hand.Count; i < _views.Count; i++)
                _views[i].gameObject.SetActive(false);
        }

        public Vector3 PositionOf(Tile tile)
        {
            DominoTileView view = Find(tile);
            return view ? view.transform.position : _container.position;
        }

        public Vector2 SizeOf(Tile tile)
        {
            DominoTileView view = Find(tile);
            return view ? view.Rect.rect.size : Vector2.zero;
        }

        public void Reveal(Tile tile, float delay)
        {
            DominoTileView view = Find(tile);
            if (!view)
                return;
            _revealing = tile;
            Transform target = view.transform;
            target.DOKill();
            target.localScale = Vector3.zero;
            target.DOScale(1f, REVEAL_TIME)
                .SetDelay(delay)
                .SetEase(Ease.OutBack)
                .OnComplete(() => _revealing = null);
        }

        public void Rebuild() => LayoutRebuilder.ForceRebuildLayoutImmediate(_container);

        private DominoTileView Find(Tile tile)
        {
            foreach (DominoTileView view in _views)
                if (view.gameObject.activeSelf && view.Tile == tile)
                    return view;
            return null;
        }

        private void OnDestroy()
        {
            foreach (DominoTileView view in _views)
                if (view)
                    view.transform.DOKill();
        }

        public void ClearSelection()
        {
            if (_selected)
                _selected.SetSelected(false);
            _selected = null;
            Deselected?.Invoke();
        }

        private DominoTileView Rent(int index)
        {
            while (_views.Count <= index)
            {
                DominoTileView created = Instantiate(_tilePrefab, _container);
                created.Clicked += OnClicked;
                _views.Add(created);
            }
            DominoTileView view = _views[index];
            view.gameObject.SetActive(true);
            return view;
        }

        private void OnClicked(DominoTileView view)
        {
            if (_selected == view)
            {
                ClearSelection();
                return;
            }
            Select(view, true);
        }

        private void Select(DominoTileView view, bool notify)
        {
            if (_selected)
                _selected.SetSelected(false);
            _selected = view;
            view.SetSelected(true);
            if (notify)
                Selected?.Invoke(view.Tile);
        }
    }
}
