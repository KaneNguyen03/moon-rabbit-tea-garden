namespace VuonTra.Core
{
    public static class FreshGarden
    {
        public static void Begin(LoadResult loaded, string firstRabbitName, long now)
        {
            GameState s = loaded.State;
            Rabbits.GiftFirst(s, firstRabbitName);
            s.LastSeenUnixSeconds = now;
            s.IntrosKnown = true;
        }
    }
}
