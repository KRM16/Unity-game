using UnityEngine;

namespace SignQuest
{
    /// <summary>
    /// Single color source for SignQuest2D derived from the Cozy Pixel-Art Meadow Art Bible.
    /// </summary>
    public static class Palette
    {
        public static readonly Color32 SkyTop         = new Color32(0x1E, 0x2B, 0x48, 0xFF);
        public static readonly Color32 SkyMid         = new Color32(0x31, 0x4B, 0x73, 0xFF);
        public static readonly Color32 CloudLight     = new Color32(0xEA, 0xE4, 0xD3, 0xFF);
        public static readonly Color32 CloudShade     = new Color32(0xBD, 0xC6, 0xD9, 0xFF);

        public static readonly Color32 HillBack       = new Color32(0x2E, 0x4F, 0x4F, 0xFF);
        public static readonly Color32 GrassTop       = new Color32(0x52, 0x8C, 0x5C, 0xFF);
        public static readonly Color32 GrassBase      = new Color32(0x3B, 0x6B, 0x47, 0xFF);
        public static readonly Color32 TreeCrown      = new Color32(0x3E, 0x7A, 0x54, 0xFF);
        public static readonly Color32 TreeHighlight  = new Color32(0x69, 0xA8, 0x6D, 0xFF);
        public static readonly Color32 Wood           = new Color32(0x8D, 0x6E, 0x52, 0xFF);
        public static readonly Color32 WoodDark       = new Color32(0x5C, 0x44, 0x32, 0xFF);
        public static readonly Color32 PathDirt       = new Color32(0x9E, 0x7B, 0x56, 0xFF);
        public static readonly Color32 PathEdge       = new Color32(0x6E, 0x52, 0x38, 0xFF);

        public static readonly Color32 HeroCoat       = new Color32(0xF4, 0xA2, 0x61, 0xFF);
        public static readonly Color32 HeroCoatDark   = new Color32(0xC9, 0x6F, 0x4A, 0xFF);
        public static readonly Color32 HeroScarf      = new Color32(0xF7, 0xF1, 0xE1, 0xFF);
        public static readonly Color32 HeroSkin       = new Color32(0xF5, 0xCB, 0xA7, 0xFF);
        public static readonly Color32 HeroHair       = new Color32(0x3D, 0x2B, 0x3D, 0xFF);

        public static readonly Color32 Outline        = new Color32(0x14, 0x18, 0x24, 0xFF);
        public static readonly Color32 Transparent    = new Color32(0x00, 0x00, 0x00, 0x00);

        public static readonly Color32 SignCardPaper  = new Color32(0xFB, 0xF6, 0xEA, 0xFF);
        public static readonly Color32 SignCardBorder = new Color32(0x3A, 0x44, 0x66, 0xFF);
        public static readonly Color32 PanelBg        = new Color32(0x19, 0x1E, 0x30, 0xEB);
        public static readonly Color32 PanelInner     = new Color32(0x25, 0x2C, 0x45, 0xFF);
        public static readonly Color32 Scrim          = new Color32(0x14, 0x18, 0x24, 0xB8);

        public static readonly Color32 AccentGold     = new Color32(0xF6, 0xC9, 0x45, 0xFF);
        public static readonly Color32 AccentAmber    = new Color32(0xE0, 0x8E, 0x26, 0xFF);
        public static readonly Color32 SuccessMint    = new Color32(0x4C, 0xC9, 0x8A, 0xFF);
        public static readonly Color32 CoralWarn      = new Color32(0xE7, 0x6F, 0x51, 0xFF);
        public static readonly Color32 HeartRed       = new Color32(0xE6, 0x5A, 0x65, 0xFF);
        public static readonly Color32 HeartEmpty     = new Color32(0x3D, 0x45, 0x60, 0xFF);

        public static readonly Color32 TextLight      = new Color32(0xFF, 0xF8, 0xEB, 0xFF);
        public static readonly Color32 TextMuted      = new Color32(0xB8, 0xC4, 0xDC, 0xFF);
        public static readonly Color32 TextDark       = new Color32(0x19, 0x1E, 0x30, 0xFF);

        public static readonly Color32 HandSkin       = new Color32(0xF7, 0xCF, 0xB0, 0xFF);
        public static readonly Color32 HandShadow     = new Color32(0xD8, 0xA1, 0x7E, 0xFF);

        public static readonly Color32 HighContrastBg = new Color32(0x0D, 0x10, 0x1A, 0xFF);
        public static readonly Color32 HighContrastBorder = new Color32(0xFF, 0xE6, 0x4D, 0xFF);

        public static Color WithAlpha(Color32 c, float alpha)
        {
            Color col = c;
            col.a = Mathf.Clamp01(alpha);
            return col;
        }
    }
}
