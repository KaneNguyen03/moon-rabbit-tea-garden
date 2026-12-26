using System.Linq;
using System.Reflection;
using UnityEngine;
using UnityEngine.UI;
using VuonTra.Core;
using VuonTra.Game;
using VuonTra.Game.UI;
using L10n = VuonTra.Game.L10n;
using Motion = VuonTra.Game.UI.Motion;

namespace VuonTra.EditorTools
{
    public static partial class PreviewShot
    {
        const BindingFlags SpotMembers = BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;

        static void RenderSpots222(GameRunner runner, GardenScreen screen)
        {
            screen.Raining = () => false;
            bool reduced = Motion.Reduced;
            try
            {
                foreach (Vector2Int frame in ViewFrames)
                    AtFrameSize(frame, () =>
                    {
                        foreach (string locale in new[] { "vi", "en" })
                            foreach (bool large in new[] { false, true })
                            {
                                L10n.SetLocale(locale);
                                UiKit.SetLargeText(large);
                                SpotScreens(runner, screen, "222s-" + frame.y + "-" + locale + (large ? "-large-" : "-"));
                            }
                    });
            }
            finally
            {
                Motion.Reduced = reduced;
                UiKit.SetLargeText(false);
                L10n.SetLocale("vi");
            }
        }

        static string SpotTrunkNote(TrunkBuy buy)
        {
            MethodInfo note = typeof(GardenScreen).GetMethod("TrunkNote", SpotMembers) ?? typeof(GardenScreen).GetMethod("NoteOf", SpotMembers);
            return (string)note.Invoke(null, new object[] { buy });
        }

        static void SpotScreens(GameRunner runner, GardenScreen screen, string name)
        {
            FeelLaneGarden(runner, screen, runner.TodayNumber);
            Motion.Reduced = true;
            GameState s = runner.State;
            screen.Refresh();
            Step(screen, 0.4f);

            ItemDef[] hats = runner.ItemDefs.Where(def => def.Slot == ItemSlot.Hat && def.Price > 0).ToArray();
            string longest = hats.Select(def => SpotTrunkNote(new TrunkBuy { Ok = true, Offer = new TrunkOffer { Kind = TrunkKind.Hat, Id = def.Id }, Hat = new Item { DefId = def.Id, Slot = ItemSlot.Hat } }))
                .OrderByDescending(note => note.Length).First();
            ItemDef hat = hats.OrderByDescending(def => L10n.T("item." + def.Id).Length).First();
            var offers = new[]
            {
                new TrunkOffer { Slot = 0, Kind = TrunkKind.Hat, Code = "hat:" + hat.Id, Id = hat.Id, Price = 60, FullPrice = 60 },
                new TrunkOffer { Slot = 1, Kind = TrunkKind.Jars, Code = "jars", Id = "jars", Amount = Trunk.JarsAmount, Price = Trunk.JarsPrice, FullPrice = Trunk.JarsPrice },
                new TrunkOffer { Slot = 2, Kind = TrunkKind.Clovers, Code = "clovers", Id = "clovers", Amount = Trunk.CloversAmount, Price = Trunk.CloversPrice, FullPrice = Trunk.CloversPrice },
                new TrunkOffer { Slot = 3, Kind = TrunkKind.Lantern, Code = "lantern:0", Id = "lantern:0", Price = Trunk.LanternPrice, FullPrice = Trunk.LanternPrice },
            };
            screen.TrunkCard.Open(new TrunkShelf { Open = true, CloseHour = 13, NextHour = 19, Offers = offers });
            screen.TrunkCard.Card.localScale = Vector3.one;
            screen.TrunkCard.ShowNote(longest);
            HoldFrame(screen.Cam);
            Capture(screen, name + "ruong-mua");
            screen.TrunkCard.ShowNote(SpotTrunkNote(new TrunkBuy { Ok = true, Offer = new TrunkOffer { Kind = TrunkKind.Jars, Amount = Trunk.JarsAmount }, Jars = 1, JarClovers = Trunk.JarsAmount - 1 }));
            HoldFrame(screen.Cam);
            Capture(screen, name + "ruong-hu-trang");
            screen.TrunkCard.Close();
            Step(screen, 0.3f);

            int[] fish = (int[])s.Fish.Clone();
            for (int i = 0; i < s.Fish.Length; i++) s.Fish[i] = 9;
            Rabbit rabbit = s.Rabbits.FirstOrDefault(r => !Rabbits.FullHearts(r)) ?? Rabbits.Arrive(s, 3, "Bánh Trôi", 0.5);
            screen.Detail.Open(runner.Defs, s, rabbit.Id);
            Step(screen, 0.4f);
            Capture(screen, name + "tho-cho-an");
            screen.Detail.Close();
            System.Array.Copy(fish, s.Fish, fish.Length);
            Step(screen, 0.3f);
            SpotPhoto(screen, name + "anh-xin");
        }

        static void SpotPhoto(GardenScreen screen, string name)
        {
            var picture = new Texture2D(16, 9);
            screen.EnterPhotoMode();
            Step(screen, 0.4f);
            typeof(GardenScreen).GetMethod("ReviewPhoto", SpotMembers, null, new[] { typeof(string), typeof(Texture2D) }, null).Invoke(screen, new object[] { LongAndroidPhoto, picture });
            var gift = (Text)typeof(GardenScreen).GetField("_photoGift", SpotMembers).GetValue(screen);
            var ask = (Text)typeof(GardenScreen).GetField("_photoAskLine", SpotMembers).GetValue(screen);
            gift.text = L10n.T("photo.gift", Photos.GiftGolden);
            ask.text = L10n.T("photo.ask.paid", L10n.Code.StartsWith("en", System.StringComparison.Ordinal) ? "Strawberries" : "Bánh Trôi Ơi", new BigNum(888888888d).Short());
            ask.gameObject.SetActive(true);
            Step(screen, 0.3f);
            Capture(screen, name);
            ask.gameObject.SetActive(false);
            screen.ExitPhotoMode();
            Step(screen, 0.4f);
            Object.DestroyImmediate(picture);
        }
    }
}
