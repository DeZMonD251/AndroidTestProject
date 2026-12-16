using System;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;

namespace Main.Games.Domino
{
    public sealed class DominoRevealPanel : MonoBehaviour
    {
        [SerializeField] private GameObject[] _rows;
        [SerializeField] private TMP_Text[] _names;
        [SerializeField] private DominoTileView[] _tiles;
        [SerializeField] private TMP_Text _footer;
        [SerializeField] private LocalizedString _starterText = new();

        public void Show(int playerCount, Func<int, string> nameOf, Tile[] highest, int starter)
        {
            for (int i = 0; i < _rows.Length; i++)
            {
                bool used = i < playerCount;
                _rows[i].SetActive(used);
                if (!used)
                    continue;
                _names[i].text = nameOf(i);
                _names[i].color = i == starter ? DominoPalette.Gold : DominoPalette.Cream;
                _tiles[i].Show(highest[i], highest[i].High);
                _tiles[i].SetInteractable(false);
            }
            _footer.text = _starterText.GetLocalizedString(nameOf(starter));
            gameObject.SetActive(true);
        }

        public void Hide() => gameObject.SetActive(false);
    }
}
