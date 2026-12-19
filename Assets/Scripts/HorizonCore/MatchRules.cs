using System;

namespace ProjectHorizon
{
    public enum RoundOutcome { None, Draw, Player1, Player2 }

    // No scene or input dependencies: match rules can be tested independently.
    public sealed class MatchRules
    {
        public int Target { get; }
        public int Score1 { get; private set; }
        public int Score2 { get; private set; }
        public bool IsComplete => Score1 >= Target || Score2 >= Target;
        public RoundOutcome Winner => !IsComplete ? RoundOutcome.None :
            (Score1 >= Target ? RoundOutcome.Player1 : RoundOutcome.Player2);

        public MatchRules(int target)
        {
            if (target < 1 || target > 5)
                throw new ArgumentOutOfRangeException(nameof(target));
            Target = target;
        }

        public RoundOutcome RecordRound(bool player1Dead, bool player2Dead)
        {
            if (IsComplete || (!player1Dead && !player2Dead)) return RoundOutcome.None;
            if (player1Dead && player2Dead) return RoundOutcome.Draw;
            if (player1Dead)
            {
                Score2++;
                return RoundOutcome.Player2;
            }
            Score1++;
            return RoundOutcome.Player1;
        }
    }
}
