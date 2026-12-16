using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Main.Games.Domino
{
    public sealed class DominoAvatarView : MonoBehaviour
    {
        [SerializeField] private Image _frame;
        [SerializeField] private TMP_Text _initials;

        public void Show(string playerName, bool active)
        {
            _initials.text = Initials(playerName);
            _frame.color = active ? Color.white : DominoPalette.Idle;
        }

        private static string Initials(string playerName)
        {
            if (string.IsNullOrEmpty(playerName))
                return string.Empty;
            string first = char.ToUpperInvariant(playerName[0]).ToString();
            char last = playerName[^1];
            return playerName.Length > 1 && char.IsDigit(last) ? first + last : first;
        }
    }
}
