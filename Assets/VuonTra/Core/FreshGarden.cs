namespace VuonTra.Core
{
    public static class FreshGarden
    {
        public static void Begin(GameState s, string firstRabbitName, long now)
        {
            Rabbits.GiftFirst(s, firstRabbitName);
            s.LastSeenUnixSeconds = now;
            s.IntrosKnown = true;
        }
    }
}
