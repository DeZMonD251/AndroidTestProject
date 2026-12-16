using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;
using UnityEngine.Localization;
using Random = UnityEngine.Random;

namespace Main.Games.Domino
{
    public sealed class DominoRules : GameRules
    {
        private const int HUMAN = 0;
        private const string SAVE_ID = "domino";

        [SerializeField] private float _botDelay = 0.6f;
        [SerializeField] private float _drawDelay = 0.3f;
        [SerializeField] private float _passDelay = 0.8f;
        [SerializeField] private float _revealDelay = 2f;
        [SerializeField] private float _summaryDelay = 2.5f;
        [SerializeField] private LocalizedString _youName = new();
        [SerializeField] private LocalizedString _botName = new();
        [SerializeField] private LocalizedString _winnerText = new();

        private readonly List<IDominoBot> _bots = new();
        private readonly List<int> _levels = new();
        private WaitForSeconds _botWait;
        private WaitForSeconds _drawWait;
        private WaitForSeconds _passWait;
        private WaitForSeconds _revealWait;
        private WaitForSeconds _summaryWait;
        private Coroutine _routine;
        private bool _awaitingRound;
        private bool _running;

        public event Action RevealEnded;
        public event Action HumanTurnStarted;

        public DominoMatch Match { get; } = new();
        public bool AwaitingHuman { get; private set; }
        public override bool CanResume => GameSaveStorage.Exists(SAVE_ID);

        private void Awake()
        {
            _botWait = new WaitForSeconds(_botDelay);
            _drawWait = new WaitForSeconds(_drawDelay);
            _passWait = new WaitForSeconds(_passDelay);
            _revealWait = new WaitForSeconds(_revealDelay);
            _summaryWait = new WaitForSeconds(_summaryDelay);
        }

        private void OnApplicationPause(bool paused)
        {
            if (paused)
                Save();
        }

        private void OnApplicationQuit() => Save();

        public override void Begin()
        {
            Abort();
            GameSaveStorage.Delete(SAVE_ID);
            Match.Setup(DominoSettings.Mode, DominoSettings.Target, DominoSettings.Bots);
            CreateBots(DominoSettings.Level);
            _running = true;
            _routine = StartCoroutine(Run(false));
        }

        public override void Resume()
        {
            Abort();
            if (!GameSaveStorage.TryLoad(SAVE_ID, out DominoSave save) || save.Match == null)
            {
                GameSaveStorage.Delete(SAVE_ID);
                Begin();
                return;
            }
            Match.Restore(save.Match);
            CreateBots(save.Bots);
            _running = true;
            _routine = StartCoroutine(Run(true));
        }

        public override void Abort()
        {
            if (_routine != null)
                StopCoroutine(_routine);
            _routine = null;
            _running = false;
            AwaitingHuman = false;
            _awaitingRound = false;
        }

        public void ContinueRound() => _awaitingRound = false;

        public void ExitToMenu()
        {
            if (!_awaitingRound)
                return;
            Save();
            RequestExit();
        }

        public string NameOf(int player) => player == HUMAN ? _youName.GetLocalizedString()
            : player > 0 ? _botName.GetLocalizedString(player)
            : "—";

        public bool Play(Tile tile, int end)
        {
            if (!AwaitingHuman || !Match.CanPlay(HUMAN, tile, end))
                return false;
            AwaitingHuman = false;
            Match.Play(HUMAN, tile, end);
            return true;
        }

        public bool CanDraw(int slot)
            => AwaitingHuman && Match.CanDraw(HUMAN) && slot >= 0 && slot < Match.BazaarSize && !Match.IsTaken(slot);

        public bool Draw(int slot)
        {
            if (!CanDraw(slot))
                return false;
            Match.Draw(HUMAN, slot);
            Save();
            if (Match.HasMove(HUMAN) || Match.CanDraw(HUMAN))
                return true;
            AwaitingHuman = false;
            Match.Pass(HUMAN);
            return true;
        }

        private IEnumerator Run(bool resume)
        {
            while (true)
            {
                if (!resume || Match.RoundOver)
                {
                    Match.StartRound();
                    Save();
                    if (Match.Round == 1)
                    {
                        yield return _revealWait;
                        RevealEnded?.Invoke();
                    }
                }
                resume = false;

                while (!Match.RoundOver)
                {
                    int player = Match.Current;
                    if (Match.IsFish())
                    {
                        Match.TakeFish(player);
                        break;
                    }
                    Save();

                    if (Match.Players[player].IsHuman)
                    {
                        if (!Match.HasMove(player) && !Match.CanDraw(player))
                        {
                            yield return _passWait;
                            Match.Pass(player);
                            continue;
                        }
                        AwaitingHuman = true;
                        HumanTurnStarted?.Invoke();
                        while (AwaitingHuman)
                            yield return null;
                        Save();
                        continue;
                    }

                    yield return _botWait;
                    while (Match.CanDraw(player))
                    {
                        Match.Draw(player);
                        Save();
                        yield return _drawWait;
                    }

                    if (Match.HasMove(player))
                    {
                        DominoMove move = _bots[player].Choose(Match, player, Match.Moves(player));
                        Match.Play(player, move.Tile, move.End);
                    }
                    else
                    {
                        Match.Pass(player);
                        yield return _passWait;
                    }
                }

                if (Match.IsOver)
                {
                    yield return _summaryWait;
                    break;
                }

                Save();
                _awaitingRound = true;
                while (_awaitingRound)
                    yield return null;
            }

            _routine = null;
            _running = false;
            GameSaveStorage.Delete(SAVE_ID);
            Finish(BuildResult());
        }

        private void Save()
        {
            if (!_running || Match.IsOver)
                return;
            GameSaveStorage.Save(SAVE_ID, new DominoSave { Match = Match.Capture(), Bots = _levels.ToArray() });
        }

        private void CreateBots(BotLevel level)
        {
            int[] levels = new int[Match.Players.Count];
            for (int i = 1; i < levels.Length; i++)
                levels[i] = (int)(level == BotLevel.Random ? (BotLevel)Random.Range(0, 3) : level);
            CreateBots(levels);
        }

        private void CreateBots(int[] levels)
        {
            _bots.Clear();
            _levels.Clear();
            _bots.Add(null);
            _levels.Add(0);
            for (int i = 1; i < Match.Players.Count; i++)
            {
                int level = levels != null && i < levels.Length ? levels[i] : 0;
                _levels.Add(level);
                _bots.Add(CreateBot((BotLevel)level));
            }
        }

        private static IDominoBot CreateBot(BotLevel level) => level switch
        {
            BotLevel.Medium => new MediumBot(),
            BotLevel.Hard => new HardBot(),
            _ => new EasyBot(),
        };

        private GameResult BuildResult()
        {
            List<DominoPlayer> reached = Match.Players.Where(p => p.Score >= Match.Target).ToList();
            DominoPlayer winner = reached.Count == 1 ? reached[0] : null;
            GameOutcome outcome = reached.Count >= 2 ? GameOutcome.Draw
                : winner != null && winner.IsHuman ? GameOutcome.Win
                : GameOutcome.Lose;

            StringBuilder text = new();
            if (outcome == GameOutcome.Lose && winner != null)
                text.Append(_winnerText.GetLocalizedString(NameOf(winner.Index))).Append("\n\n");
            foreach (DominoPlayer p in Match.Players)
                text.Append(NameOf(p.Index)).Append("   ").Append(p.Score).Append('\n');
            return new GameResult(outcome, text.ToString());
        }
    }
}
