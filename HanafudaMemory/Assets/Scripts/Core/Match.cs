using System;
using System.Collections.Generic;
using System.Linq;

namespace Hanafuda.Core
{
    public enum MatchPhase { WaitingFirst, WaitingSecond, Resolving, Finished }

    public enum MatchOutcome { Undecided, FirstSeatWins, SecondSeatWins, Draw }

    public sealed class PlayerState
    {
        private readonly List<Card> captured = new List<Card>();

        public IReadOnlyList<Card> Captured => captured;
        public IReadOnlyList<YakuResult> Yaku { get; private set; } = Array.Empty<YakuResult>();
        public int Score { get; private set; }

        /// <summary>札を加え、新しく成立した役と点が増えた役を返す。</summary>
        internal List<YakuResult> Capture(params Card[] cards)
        {
            var before = Yaku.ToDictionary(y => y.Type, y => y.Points);
            captured.AddRange(cards);
            Yaku = Core.Yaku.Evaluate(captured);
            Score = Yaku.Sum(y => y.Points);
            return Yaku.Where(y => !before.TryGetValue(y.Type, out var points) || points != y.Points).ToList();
        }
    }

    public sealed class TurnResult
    {
        public int Player { get; internal set; }
        public int FirstPosition { get; internal set; }
        public int SecondPosition { get; internal set; }
        public bool Matched { get; internal set; }
        public IReadOnlyList<YakuResult> NewYaku { get; internal set; } = Array.Empty<YakuResult>();
    }

    /// <summary>1回の対戦の進行。画面には依存しない。</summary>
    public sealed class Match
    {
        private readonly Card[] board;
        private readonly bool[] taken = new bool[Deck.Size];
        private readonly PlayerState[] players = { new PlayerState(), new PlayerState() };

        public MatchPhase Phase { get; private set; } = MatchPhase.WaitingFirst;
        public int CurrentPlayer { get; private set; }
        public int FirstPosition { get; private set; } = -1;
        public int SecondPosition { get; private set; } = -1;
        public int Remaining { get; private set; } = Deck.Size;
        public IReadOnlyList<PlayerState> Players => players;

        public Match(int seed)
        {
            var random = new Random(seed);
            board = Deck.Shuffled(random);
            CurrentPlayer = random.Next(2);
        }

        public Card CardAt(int position) => board[position];
        public bool IsTaken(int position) => taken[position];

        public bool IsFaceUp(int position) =>
            !taken[position] && (position == FirstPosition || position == SecondPosition);

        public IEnumerable<int> FaceDownPositions() =>
            Enumerable.Range(0, Deck.Size).Where(p => !taken[p] && !IsFaceUp(p));

        /// <summary>札をめくる。めくれない状態や札なら false を返し、何も変えない。</summary>
        public bool Flip(int position)
        {
            if (position < 0 || position >= Deck.Size || taken[position] || IsFaceUp(position)) return false;
            switch (Phase)
            {
                case MatchPhase.WaitingFirst:
                    FirstPosition = position;
                    Phase = MatchPhase.WaitingSecond;
                    return true;
                case MatchPhase.WaitingSecond:
                    SecondPosition = position;
                    Phase = MatchPhase.Resolving;
                    return true;
                default:
                    return false;
            }
        }

        /// <summary>判定待ちの2枚が同じ月なら true。</summary>
        public bool IsMatchPending =>
            Phase == MatchPhase.Resolving && board[FirstPosition].Month == board[SecondPosition].Month;

        /// <summary>めくった2枚を判定し、獲得または手番の交代を行う。</summary>
        public TurnResult Resolve()
        {
            if (Phase != MatchPhase.Resolving) throw new InvalidOperationException("2枚めくる前に判定はできません");

            var first = board[FirstPosition];
            var second = board[SecondPosition];
            var result = new TurnResult
            {
                Player = CurrentPlayer,
                FirstPosition = FirstPosition,
                SecondPosition = SecondPosition,
                Matched = IsMatchPending
            };

            if (result.Matched)
            {
                taken[FirstPosition] = taken[SecondPosition] = true;
                Remaining -= 2;
                result.NewYaku = players[CurrentPlayer].Capture(first, second);
            }
            else
            {
                CurrentPlayer = 1 - CurrentPlayer;
            }

            FirstPosition = SecondPosition = -1;
            Phase = Remaining == 0 ? MatchPhase.Finished : MatchPhase.WaitingFirst;
            return result;
        }

        public MatchOutcome Outcome =>
            Phase != MatchPhase.Finished ? MatchOutcome.Undecided : Judge(players[0].Score, players[1].Score);

        public static MatchOutcome Judge(int firstSeat, int secondSeat) =>
            firstSeat > secondSeat ? MatchOutcome.FirstSeatWins
            : secondSeat > firstSeat ? MatchOutcome.SecondSeatWins
            : MatchOutcome.Draw;
    }
}
