using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace Main.Games.Domino
{
    public sealed class DominoOpponentView : MonoBehaviour
    {
        [SerializeField] private TMP_Text _name;
        [SerializeField] private TMP_Text _score;
        [SerializeField] private TMP_Text _count;
        [SerializeField] private DominoAvatarView _avatar;
        [SerializeField] private RectTransform _backs;
        [SerializeField] private DominoTileView _tilePrefab;

        private readonly List<DominoTileView> _views = new();

        public Vector3 Position => _backs.position;

        public void Refresh(DominoPlayer player, string playerName, bool isCurrent)
        {
            _name.text = playerName;
            _score.text = player.Score.ToString();
            _count.text = player.Hand.Count.ToString();
            _avatar.Show(playerName, isCurrent);
            for (int i = 0; i < player.Hand.Count; i++)
                Rent(i).ShowBack();
            for (int i = player.Hand.Count; i < _views.Count; i++)
                _views[i].gameObject.SetActive(false);
        }

        private DominoTileView Rent(int index)
        {
            while (_views.Count <= index)
            {
                DominoTileView created = Instantiate(_tilePrefab, _backs);
                created.SetInteractable(false);
                _views.Add(created);
            }
            DominoTileView view = _views[index];
            view.gameObject.SetActive(true);
            return view;
        }
    }
}
