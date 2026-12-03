using UnityEngine;

namespace ChuanYue.App
{
    /// <summary>Own palette, measured from the confirmed v4 direction.
    /// Bright blue sky + gold + ice-blue white; NOT copied art.</summary>
    public static class Palette
    {
        public static Color CyanBtn   { get { return Hex("1ACCD2"); } }
        public static Color GoldBtn   { get { return Hex("F7D56D"); } }
        public static Color BlueBtn   { get { return Hex("A3D3F5"); } }
        public static Color PopupTop  { get { return Hex("78B9C0"); } }
        public static Color PopupBg   { get { return Hex("EBF8FC"); } }
        public static Color TableFelt { get { return Hex("397475"); } }
        public static Color SkyTop    { get { return Hex("2E7CD6"); } }
        public static Color SkyLight  { get { return Hex("8FC3EA"); } }
        public static Color Marble    { get { return Hex("E9E7E2"); } }
        public static Color AccentRed { get { return Hex("F2703A"); } }
        public static Color TileFace  { get { return Hex("FFF8E7"); } }
        public static Color Ink       { get { return Hex("222222"); } }
        public static Color White     { get { return Color.white; } }

        public static Color Hex(string h)
        {
            Color c;
            ColorUtility.TryParseHtmlString("#" + h, out c);
            return c;
        }
    }
}
