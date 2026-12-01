using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using VuonTra.Core;

namespace VuonTra.Game.UI
{
    public static class LanternSwatch
    {
        public static readonly Rect Head = new Rect(58f / 120f, 115f / 240f, 56f / 120f, 70f / 240f);

        static readonly Dictionary<Sprite, Sprite> Heads = new Dictionary<Sprite, Sprite>();

        public static Sprite Art(GameCatalog catalog, int lanternColor) => GardenScreen.LanternArt(catalog, lanternColor);

        public static Sprite HeadOf(Sprite lantern)
        {
            if (lantern == null) return null;
            if (Heads.TryGetValue(lantern, out Sprite head) && head != null) return head;
            Rect whole = lantern.rect;
            var crop = new Rect(whole.x + whole.width * Head.x, whole.y + whole.height * Head.y, whole.width * Head.width, whole.height * Head.height);
            head = Sprite.Create(lantern.texture, crop, new Vector2(0.5f, 0.5f), lantern.pixelsPerUnit, 0, SpriteMeshType.FullRect);
            head.name = lantern.name + " head";
            Heads[lantern] = head;
            return head;
        }

        public static Sprite SpriteFor(GameCatalog catalog, int lanternColor)
        {
            Sprite art = Art(catalog, lanternColor);
            return art != null ? HeadOf(art) : catalog.Round;
        }

        public static Color TintFor(GameCatalog catalog, int lanternColor) =>
            Art(catalog, lanternColor) != null ? GardenScreen.LanternTint(lanternColor) : Palette.Hex(MonthPass.LanternHex(lanternColor));

        public static Image Add(RectTransform rt, GameCatalog catalog, int lanternColor)
        {
            Image lantern = rt.AddImage(SpriteFor(catalog, lanternColor), TintFor(catalog, lanternColor));
            lantern.preserveAspect = true;
            return lantern;
        }
    }
}
