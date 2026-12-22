using System;
using System.Collections.Generic;
using VuonTra.Core;

namespace VuonTra.Game
{
    public sealed partial class GameRunner
    {
        public event Action<WishGrant> WishGranted;
        public event Action<Wish> WishMade;

        public Personality TemperOf(Rabbit r) => Wishes.TemperOf(Likes, r);

        public Wish WishOf(long rabbitId) => Wishes.Of(State, rabbitId);

        void NoteWishes()
        {
            Tell(Wishes.Check(Defs, State));
            if (!Wishes.CanRoll(State, TodayNumber, State.PlaySeconds)) return;
            foreach (Wish wish in Wishes.Roll(Defs, Likes, State, TodayNumber, State.PlaySeconds, Roll))
            {
                Rabbit r = Rabbits.Find(State, wish.Rabbit);
                Analytics.LogWishShown(wish, TemperOf(r), Rabbits.HeartsOf(r));
                WishMade?.Invoke(wish);
            }
        }

        bool Tell(List<WishGrant> grants)
        {
            foreach (WishGrant grant in grants)
            {
                Analytics.LogWishDone(grant, TemperOf(Rabbits.Find(State, grant.Wish.Rabbit)), TodayNumber);
                if (grant.Bond.TenHearts) NoteReview(ReviewMoment.TenHearts);
                WishGranted?.Invoke(grant);
            }
            return grants.Count > 0;
        }

        bool NoteWishPet(long rabbitId, bool found) => found && Tell(Wishes.NotePet(Defs, State, rabbitId, TodayNumber));

        bool NoteWishFed(long rabbitId, int fish, bool fed) => Tell(Wishes.NoteFed(Defs, State, rabbitId, fish, fed));

        void NoteWishGame() => Tell(Wishes.NoteMiniGame(Defs, State));

        HashSet<long> RabbitIds()
        {
            var ids = new HashSet<long>();
            foreach (Rabbit r in State.Rabbits) ids.Add(r.Id);
            return ids;
        }

        void CarryWishes(HashSet<long> before, Rabbit merged)
        {
            if (merged == null) return;
            before.ExceptWith(RabbitIds());
            Wishes.Carry(State, before, merged.Id);
        }
    }
}
