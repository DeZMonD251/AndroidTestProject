using System;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Main.Games.Domino
{
    public sealed class DominoBazaarPanel : MonoBehaviour
    {
        [SerializeField] private RectTransform _grid;
        [SerializeField] private DominoTileView _tilePrefab;
        [SerializeField] private Button _closeButton;
        [SerializeField] private RectTransform _flyLayer;
        [SerializeField] private float _flyTime = 0.4f;

        private readonly List<DominoTileView> _slots = new();
        private DominoTileView _flyer;

        public event Action<int> SlotClicked;

        public float FlyTime => _flyTime;

        private void Awake() => _closeButton.onClick.AddListener(Close);

        private void OnDestroy()
        {
            if (_flyer)
                _flyer.transform.DOKill();
        }

        public void Open() => gameObject.SetActive(true);

        public void Close() => gameObject.SetActive(false);

        public void Refresh(DominoMatch match, Func<int, bool> canDraw)
        {
            int size = match.BazaarSize;
            for (int slot = 0; slot < size; slot++)
            {
                DominoTileView view = Rent(slot);
                bool taken = match.IsTaken(slot);
                view.ShowBack();
                view.SetDimmed(taken);
                view.SetInteractable(!taken && canDraw(slot));
            }
            for (int slot = size; slot < _slots.Count; slot++)
                _slots[slot].gameObject.SetActive(false);
        }

        public void Fly(int slot, Tile tile, Vector3 target, Vector2 targetSize)
        {
            if (slot < 0 || slot >= _slots.Count || !gameObject.activeInHierarchy)
                return;
            DominoTileView source = _slots[slot];
            if (!_flyer)
            {
                _flyer = Instantiate(_tilePrefab, _flyLayer);
                _flyer.SetInteractable(false);
            }

            RectTransform rect = _flyer.Rect;
            rect.DOKill();
            _flyer.gameObject.SetActive(true);
            _flyer.transform.SetAsLastSibling();
            _flyer.ShowBack();
            _flyer.SetDimmed(false);
            rect.sizeDelta = source.Rect.rect.size;
            rect.position = source.transform.position;
            rect.localScale = Vector3.one;

            float half = _flyTime * 0.5f;
            DOTween.Sequence()
                .Join(rect.DOMove(target, _flyTime).SetEase(Ease.InOutCubic))
                .Join(rect.DOSizeDelta(targetSize, _flyTime))
                .Insert(0f, rect.DOScaleX(0f, half).SetEase(Ease.InQuad).OnComplete(() => _flyer.Show(tile, tile.High)))
                .Insert(half, rect.DOScaleX(1f, half).SetEase(Ease.OutQuad))
                .OnComplete(() => _flyer.gameObject.SetActive(false))
                .SetTarget(rect);
        }

        private DominoTileView Rent(int slot)
        {
            while (_slots.Count <= slot)
            {
                DominoTileView created = Instantiate(_tilePrefab, _grid);
                int index = _slots.Count;
                created.Clicked += _ => SlotClicked?.Invoke(index);
                _slots.Add(created);
            }
            DominoTileView view = _slots[slot];
            view.gameObject.SetActive(true);
            return view;
        }
    }
}
