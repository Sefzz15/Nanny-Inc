using UnityEngine;

namespace NannyInc.Prototype
{
    /// <summary>Every colour in the prototype, in one place, so the look can be retuned in seconds.</summary>
    public static class Theme
    {
        static Color Hex(int rgb) => new Color(((rgb >> 16) & 0xFF) / 255f, ((rgb >> 8) & 0xFF) / 255f, (rgb & 0xFF) / 255f);

        public static readonly Color Background = Hex(0x2A2340);
        public static readonly Color Header     = Hex(0x1E1930);
        public static readonly Color Card       = Hex(0x3C3358);
        public static readonly Color CardHot    = Hex(0x5A4C82);   // flashed on tap
        public static readonly Color CardDone   = Hex(0x2F4A42);   // maxed and automated
        public static readonly Color Track      = Hex(0x241E38);

        public static readonly Color Text       = Hex(0xF4F0FF);
        public static readonly Color TextDim    = Hex(0xA79ECB);
        public static readonly Color Coin       = Hex(0xFFC94A);
        public static readonly Color Diamond    = Hex(0x6FE3FF);

        public static readonly Color Upgrade    = Hex(0x3FA97A);
        public static readonly Color Helper     = Hex(0x4A7FD4);

        // Placeholder station colours, standing in for art (plan section 13).
        public static readonly Color Bottle     = Hex(0xF6A6C1);
        public static readonly Color Diaper     = Hex(0x7ED6C4);
        public static readonly Color Bath       = Hex(0x6FB3F2);
    }
}
