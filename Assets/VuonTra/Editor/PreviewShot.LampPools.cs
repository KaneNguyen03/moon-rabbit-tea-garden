using System.Collections.Generic;
using System.Globalization;
using System.IO;
using UnityEngine;
using UnityEngine.UI;
using VuonTra.Game.UI;

namespace VuonTra.EditorTools
{
    public static partial class PreviewShot
    {
        public const string LampPoolsFolder = "Logs/shot";

        public static string LampPoolsFile(string frame) => Path.Combine(LampPoolsFolder, frame + ".pools.txt");

        static void WriteLampPools(GardenScreen screen, string frame)
        {
            if (!Wanted(frame)) return;
            var canvas = (RectTransform)screen.transform.Find("Canvas");
            Transform world = screen.transform.Find("Canvas/Garden/Content");
            if (canvas == null || world == null) return;
            Rect space = canvas.rect;
            var lines = new List<string>();
            var corners = new Vector3[4];
            foreach (Image pool in world.GetComponentsInChildren<Image>(false))
            {
                if (pool.name != "LanternPool") continue;
                pool.rectTransform.GetWorldCorners(corners);
                Vector3 a = canvas.InverseTransformPoint(corners[0]), b = canvas.InverseTransformPoint(corners[2]);
                float x0 = (Mathf.Min(a.x, b.x) - space.xMin) / space.width * Width, x1 = (Mathf.Max(a.x, b.x) - space.xMin) / space.width * Width;
                float y0 = Height - (Mathf.Max(a.y, b.y) - space.yMin) / space.height * Height, y1 = Height - (Mathf.Min(a.y, b.y) - space.yMin) / space.height * Height;
                if (x1 <= 0f || x0 >= Width || y1 <= 0f || y0 >= Height) continue;
                lines.Add(string.Join(" ", PoolPath(pool.transform, world), F(x0), F(y0), F(x1), F(y1), F(pool.rectTransform.localScale.x), F(pool.color.a)));
            }
            Directory.CreateDirectory(LampPoolsFolder);
            File.WriteAllLines(LampPoolsFile(frame), lines);
        }

        static string F(float v) => v.ToString("0.###", CultureInfo.InvariantCulture);

        static string PoolPath(Transform pool, Transform world)
        {
            string path = pool.name;
            for (Transform t = pool.parent; t != null && t != world; t = t.parent) path = t.name.Replace(' ', '_') + "/" + path;
            return path + "#" + pool.GetSiblingIndex();
        }
    }
}
