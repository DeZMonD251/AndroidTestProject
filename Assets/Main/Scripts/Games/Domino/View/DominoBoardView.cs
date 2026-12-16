using System;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Main.Games.Domino
{
    public sealed class DominoBoardView : MonoBehaviour
    {
        private const int LAYOUT_BOUND = 14;

        [SerializeField] private RectTransform _area;
        [SerializeField] private RectTransform _content;
        [SerializeField] private DominoTileView _tilePrefab;
        [SerializeField] private Button _markerPrefab;
        [SerializeField] private float _unit = 28f;
        [SerializeField] private float _padding = 40f;
        [SerializeField] private float _moveTime = 0.25f;

        private readonly DominoLayout _layout = new(LAYOUT_BOUND);
        private readonly List<DominoTileView> _tiles = new();
        private readonly List<Button> _markers = new();
        private int _used;

        public event Action<int> MarkerClicked;

        private void OnDestroy()
        {
            _content.DOKill();
            foreach (DominoTileView tile in _tiles)
                tile.transform.DOKill();
        }

        public void Clear(bool spinners)
        {
            _layout.Clear(spinners);
            HideMarkers();
            for (int i = 0; i < _used; i++)
            {
                _tiles[i].transform.DOKill();
                _tiles[i].gameObject.SetActive(false);
            }
            _used = 0;
            _content.DOKill();
            _content.localScale = Vector3.one;
            _content.localPosition = Vector3.zero;
        }

        public void Place(PlaceResult result, Vector3 fromWorld)
        {
            HideMarkers();
            LayoutSlot slot = _layout.Place(result.End, result.Tile.IsDouble, result.Spinner);
            RectTransform rect = Spawn(result);
            rect.position = fromWorld;
            rect.DOLocalMove(slot.Center * _unit, _moveTime).SetEase(Ease.OutCubic);
            rect.DOLocalRotate(new Vector3(0f, 0f, slot.Angle), _moveTime).SetEase(Ease.OutCubic);
            Fit(_layout.Bounds);
        }

        public void Rebuild(bool spinners, IReadOnlyList<PlaceResult> history)
        {
            Clear(spinners);
            foreach (PlaceResult result in history)
            {
                LayoutSlot slot = _layout.Place(result.End, result.Tile.IsDouble, result.Spinner);
                RectTransform rect = Spawn(result);
                rect.localPosition = slot.Center * _unit;
                rect.localRotation = Quaternion.Euler(0f, 0f, slot.Angle);
            }
            if (history.Count > 0)
                Fit(_layout.Bounds);
        }

        private RectTransform Spawn(PlaceResult result)
        {
            DominoTileView tile = Rent();
            tile.Show(result.Tile, result.Connect);
            RectTransform rect = tile.Rect;
            rect.sizeDelta = new Vector2(_unit * 2f, _unit * 4f);
            return rect;
        }

        public void ShowMarkers(IReadOnlyList<int> ends, bool isDouble)
        {
            HideMarkers();
            RectInt bounds = _layout.Bounds;
            for (int i = 0; i < ends.Count; i++)
            {
                int end = ends[i];
                LayoutSlot slot = _layout.Preview(end, isDouble);
                Button marker = RentMarker(i);
                RectTransform rect = (RectTransform)marker.transform;
                rect.sizeDelta = new Vector2(_unit * 2f, _unit * 4f);
                rect.localPosition = slot.Center * _unit;
                rect.localRotation = Quaternion.Euler(0f, 0f, slot.Angle);
                marker.onClick.RemoveAllListeners();
                marker.onClick.AddListener(() => MarkerClicked?.Invoke(end));
                bounds = Union(bounds, slot.Rect, i == 0 && _used == 0);
            }
            Fit(bounds);
        }

        public void HideMarkers()
        {
            foreach (Button marker in _markers)
                marker.gameObject.SetActive(false);
        }

        private void Fit(RectInt bounds)
        {
            Vector2 size = new Vector2(bounds.width, bounds.height) * _unit;
            Vector2 area = _area.rect.size - Vector2.one * _padding * 2f;
            float scale = Mathf.Min(1f, area.x / Mathf.Max(size.x, 1f), area.y / Mathf.Max(size.y, 1f));
            Vector2 center = bounds.center * _unit * scale;
            _content.DOKill();
            _content.DOScale(scale, _moveTime);
            _content.DOLocalMove(-center, _moveTime);
        }

        private DominoTileView Rent()
        {
            if (_used == _tiles.Count)
            {
                DominoTileView created = Instantiate(_tilePrefab, _content);
                created.SetInteractable(false);
                _tiles.Add(created);
            }
            DominoTileView tile = _tiles[_used++];
            tile.gameObject.SetActive(true);
            tile.transform.SetAsLastSibling();
            return tile;
        }

        private Button RentMarker(int index)
        {
            while (_markers.Count <= index)
                _markers.Add(Instantiate(_markerPrefab, _content));
            Button marker = _markers[index];
            marker.gameObject.SetActive(true);
            marker.transform.SetAsLastSibling();
            return marker;
        }

        private static RectInt Union(RectInt a, RectInt b, bool replace)
        {
            if (replace)
                return b;
            int xMin = Mathf.Min(a.xMin, b.xMin);
            int yMin = Mathf.Min(a.yMin, b.yMin);
            int xMax = Mathf.Max(a.xMax, b.xMax);
            int yMax = Mathf.Max(a.yMax, b.yMax);
            return new RectInt(xMin, yMin, xMax - xMin, yMax - yMin);
        }
    }
}
