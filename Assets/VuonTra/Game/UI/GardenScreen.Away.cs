using VuonTra.Core;

namespace VuonTra.Game.UI
{
    public sealed partial class GardenScreen
    {
        bool AwayMayOpen => Shell.State == ShellState.Playing && Shell.TitleGone && !CloudChoice.IsOpen && !Arrival.IsOpen && !NewMoonMoment.IsOpen;

        void OnAwayClaimed(AwayReport away)
        {
            if (away.WorthTelling) ShowWaitingAway();
            else ShowAway(away);
        }

        void ShowWaitingAway()
        {
            if (Runner.AwayWaiting && AwayMayOpen) ShowAway(Runner.LastAway);
        }
    }
}
