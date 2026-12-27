using VuonTra.Core;

namespace VuonTra.Game
{
    public sealed partial class GameRunner
    {
        public bool AwayWaiting { get; private set; }

        void TellAway(AwayReport away)
        {
            if (away.WorthTelling)
            {
                LastAway = AwayWaiting ? Away.Join(LastAway, away) : away;
                LastAwayDoubled = false;
                AwayWaiting = true;
            }
            AwayClaimed?.Invoke(away);
        }

        public void SeeAway() => AwayWaiting = false;
    }
}
