using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace VuonTra.Core.Tests
{
    public partial class TextAndTouchSizeTests
    {
        readonly Dictionary<string, (float fill, float size, string text, string where, float width, float height)> _room = new Dictionary<string, (float, float, string, string, float, float)>();

        void Room(string where, string path, Text text, Rect r)
        {
            var gen = new TextGenerator();
            TextGenerationSettings settings = InPixels(text, gen);
            settings.verticalOverflow = VerticalWrapMode.Overflow;
            gen.Populate(text.text, settings);
            float unit = Mathf.Max(0.0001f, text.pixelsPerUnit);
            float fill;
            if (text.verticalOverflow == VerticalWrapMode.Truncate)
            {
                float lines = 0f;
                foreach (UILineInfo line in gen.lines) lines += line.height;
                fill = lines / unit / r.height;
            }
            else fill = TextFit.Height(text) / r.height;
            if (text.horizontalOverflow == HorizontalWrapMode.Overflow && !text.resizeTextForBestFit) fill = Mathf.Max(fill, text.preferredWidth / r.width);
            float size = text.resizeTextForBestFit ? settings.fontSize / unit : text.fontSize;
            if (_room.TryGetValue(path, out var was) && was.fill >= fill) return;
            _room[path] = (fill, size, text.text, where, r.width, r.height);
        }

        void WriteRoom(string name)
        {
            string folder = System.IO.Path.Combine(System.IO.Directory.GetCurrentDirectory(), "Logs", "text-room");
            System.IO.Directory.CreateDirectory(folder);
            var lines = new List<string> { "path\tfill\tsize\twidth\theight\twhere\ttext" };
            foreach (KeyValuePair<string, (float fill, float size, string text, string where, float width, float height)> room in _room.OrderBy(r => r.Key))
                lines.Add(room.Key + "\t" + room.Value.fill.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture) + "\t" + room.Value.size.ToString("0.#", System.Globalization.CultureInfo.InvariantCulture) + "\t" + Mathf.RoundToInt(room.Value.width) + "\t" + Mathf.RoundToInt(room.Value.height) + "\t" + room.Value.where.Replace("\t", " ") + "\t" + room.Value.text.Replace("\n", "⏎").Replace("\t", " "));
            System.IO.File.WriteAllLines(System.IO.Path.Combine(folder, name + ".tsv"), lines);
        }
    }
}
