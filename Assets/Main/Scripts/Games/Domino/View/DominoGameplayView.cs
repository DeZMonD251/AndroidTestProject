using System;
using System.Collections.Generic;
using System.Text;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Main.Games.Domino
{
    public sealed class DominoGameplayView : GameplayView
    {
        private const int HUMAN = 0;
        private const float TOAST_HOLD = 1.2f;
        private const float TOAST_FADE = 0.4f;

        [SerializeField] private DominoBoardView _board;
        [SerializeField] private DominoHandView _hand;
        [SerializeField] private DominoOpponentView[] _opponents;
        [SerializeField] private DominoRevealPanel _reveal;
        [SerializeField] private GameObject _roundPanel;
        [SerializeField] private TMP_Text _roundText;
        [SerializeField] private GameObject _roundButtons;
        [SerializeField] private Button _roundContinueButton;
        [SerializeField] private Button _roundExitButton;
        [SerializeField] private DominoBazaarPanel _bazaar;
        [SerializeField] private TMP_Text _infoText;
        [SerializeField] private TMP_Text _scoreText;
        [SerializeField] private TMP_Text _statusText;
        [SerializeField] private CanvasGroup _toast;
        [SerializeField] private TMP_Text _toastText;
        [SerializeField] private DominoAvatarView _avatar;
        [SerializeField] private Button _bazaarButton;
        [SerializeField] private TMP_Text _bazaarText;
        [SerializeField] private DominoGameplayTexts _texts = new();

        private readonly List<int> _ends = new();
        private DominoRules _rules;

        private DominoMatch Match => _rules.Match;

        private void OnDestroy() => _toast.DOKill();

        public override void Bind(GameRules rules)
        {
            _rules = rules as DominoRules;
            if (!_rules)
                throw new InvalidOperationException($"{nameof(DominoGameplayView)} requires {nameof(DominoRules)}");

            Match.RoundStarted += OnRoundStarted;
            Match.Revealed += (starter, highest) => _reveal.Show(Match.Players.Count, _rules.NameOf, highest, starter);
            Match.Played += OnPlayed;
            Match.Drew += OnDrew;
            Match.Restored += OnRestored;
            Match.Passed += player => Notify(_texts.Passed.GetLocalizedString(Name(player)));
            Match.Scored += (player, points) => Notify(_texts.Scored.GetLocalizedString(Name(player), points));
            Match.FishTaken += player => Notify(_texts.FishTaken.GetLocalizedString(Name(player)));
            Match.TurnChanged += OnTurnChanged;
            Match.RoundEnded += OnRoundEnded;
            _rules.RevealEnded += _reveal.Hide;
            _rules.HumanTurnStarted += OnHumanTurn;

            _hand.Selected += OnTileSelected;
            _hand.Deselected += _board.HideMarkers;
            _board.MarkerClicked += OnMarkerClicked;
            _bazaarButton.onClick.AddListener(_bazaar.Open);
            _bazaar.SlotClicked += slot => _rules.Draw(slot);
            _roundContinueButton.onClick.AddListener(_rules.ContinueRound);
            _roundExitButton.onClick.AddListener(_rules.ExitToMenu);
        }

        private void OnRoundStarted()
        {
            _board.Clear(Match.Spinners);
            ResetScreen();
        }

        private void OnRestored()
        {
            _board.Rebuild(Match.Spinners, Match.History);
            ResetScreen();
        }

        private void ResetScreen()
        {
            _hand.ClearSelection();
            _roundPanel.SetActive(false);
            _bazaar.Close();
            _reveal.Hide();
            _toast.alpha = 0f;
            _infoText.text = _texts.Info.GetLocalizedString(_texts.Mode(Match.Mode), Match.Target);
            Refresh();
        }

        private void OnDrew(int player, int slot)
        {
            if (player != HUMAN)
            {
                Notify(_texts.Drew.GetLocalizedString(Name(player)));
                return;
            }
            Refresh();
            Tile tile = Match.Players[HUMAN].Hand[^1];
            _hand.Rebuild();
            _bazaar.Fly(slot, tile, _hand.PositionOf(tile), _hand.SizeOf(tile));
            _hand.Reveal(tile, _bazaar.FlyTime);
        }

        private void OnPlayed(int player, PlaceResult result)
        {
            Vector3 from = player == HUMAN ? _hand.PositionOf(result.Tile) : _opponents[player - 1].Position;
            if (player == HUMAN)
                _hand.ClearSelection();
            _board.Place(result, from);
            Refresh();
        }

        private void OnTurnChanged()
        {
            int current = Match.Current;
            _statusText.text = current == HUMAN ? _texts.YourTurn.GetLocalizedString() : _texts.OtherTurn.GetLocalizedString(Name(current));
            Refresh();
        }

        private void OnHumanTurn()
        {
            _statusText.text = _texts.YourTurn.GetLocalizedString();
            Refresh();
            if (_hand.HasSelection)
                OnTileSelected(_hand.SelectedTile);
        }

        private void OnTileSelected(Tile tile)
        {
            _ends.Clear();
            if (_rules.AwaitingHuman)
            {
                for (int end = DominoBoard.ORIGIN; end < DominoBoard.END_COUNT; end++)
                    if (Match.CanPlay(HUMAN, tile, end))
                        _ends.Add(end);
            }
            if (_ends.Count > 0)
                _board.ShowMarkers(_ends, tile.IsDouble);
            else
                _board.HideMarkers();
        }

        private void OnMarkerClicked(int end)
        {
            if (_hand.HasSelection)
                _rules.Play(_hand.SelectedTile, end);
        }

        private void OnRoundEnded(RoundResult result)
        {
            StringBuilder text = new();
            text.Append(_texts.Round.GetLocalizedString(result.Round)).Append('\n');
            if (!result.Fish)
                text.Append(_texts.WentOut.GetLocalizedString(Name(result.Winner)));
            else if (result.FishTaker >= 0)
                text.Append(_texts.FishTaken.GetLocalizedString(Name(result.FishTaker)));
            else
                text.Append(_texts.Fish.GetLocalizedString());
            text.Append("\n\n");
            for (int i = 0; i < Match.Players.Count; i++)
            {
                DominoPlayer p = Match.Players[i];
                int delta = result.Deltas[i];
                text.Append(Name(i)).Append("   ");
                if (delta != 0)
                    text.Append(delta > 0 ? "+" : "").Append(delta).Append("   ");
                text.Append(p.Score).Append('\n');
            }
            _roundText.text = text.ToString();
            _roundButtons.SetActive(!Match.IsOver);
            _bazaar.Close();
            _roundPanel.SetActive(true);
            _board.HideMarkers();
            Refresh();
        }

        private void Refresh()
        {
            _hand.Refresh(Match.Players[HUMAN].Hand);
            string humanName = Name(HUMAN);
            _scoreText.text = _texts.Score.GetLocalizedString(humanName, Match.Players[HUMAN].Score);
            _avatar.Show(humanName, !Match.RoundOver && Match.Current == HUMAN);
            for (int i = 0; i < _opponents.Length; i++)
            {
                int player = i + 1;
                bool used = player < Match.Players.Count;
                _opponents[i].gameObject.SetActive(used);
                if (used)
                    _opponents[i].Refresh(Match.Players[player], Name(player), !Match.RoundOver && Match.Current == player);
            }
            _bazaarButton.gameObject.SetActive(Match.UsesBazaar);
            _bazaarText.text = _texts.Bazaar.GetLocalizedString(Match.BazaarCount);
            _bazaar.Refresh(Match, _rules.CanDraw);
        }

        private void Notify(string message)
        {
            Refresh();
            if (string.IsNullOrEmpty(message))
                return;
            _toast.DOKill();
            _toastText.text = message;
            _toast.alpha = 1f;
            _toast.DOFade(0f, TOAST_FADE).SetDelay(TOAST_HOLD);
        }

        private string Name(int player) => _rules.NameOf(player);
    }
}
