using System;
using System.IO;
using UnityEditor;
using UnityEngine;

public static class PixelArtGenerator
{
    static readonly Color32 Trans     = new Color32(0x00, 0x00, 0x00, 0x00);
    static readonly Color32 Outline   = new Color32(0x14, 0x18, 0x24, 0xFF);
    static readonly Color32 Skin      = new Color32(0xF7, 0xCF, 0xB0, 0xFF);
    static readonly Color32 SkinShade = new Color32(0xD8, 0xA1, 0x7E, 0xFF);
    static readonly Color32 Arrow     = new Color32(0xE0, 0x8E, 0x26, 0xFF);
    static readonly Color32 Gold      = new Color32(0xF6, 0xC9, 0x45, 0xFF);
    static readonly Color32 HeroCoat  = new Color32(0xF4, 0xA2, 0x61, 0xFF);
    static readonly Color32 HeroDark  = new Color32(0xC9, 0x6F, 0x4A, 0xFF);
    static readonly Color32 Scarf     = new Color32(0xF7, 0xF1, 0xE1, 0xFF);
    static readonly Color32 Hair      = new Color32(0x3D, 0x2B, 0x3D, 0xFF);
    static readonly Color32 GrassTop  = new Color32(0x52, 0x8C, 0x5C, 0xFF);
    static readonly Color32 GrassBase = new Color32(0x3B, 0x6B, 0x47, 0xFF);
    static readonly Color32 TreeCrown = new Color32(0x3E, 0x7A, 0x54, 0xFF);
    static readonly Color32 TreeHi    = new Color32(0x69, 0xA8, 0x6D, 0xFF);
    static readonly Color32 Wood      = new Color32(0x8D, 0x6E, 0x52, 0xFF);
    static readonly Color32 WoodDark  = new Color32(0x5C, 0x44, 0x32, 0xFF);
    static readonly Color32 Dirt      = new Color32(0x9E, 0x7B, 0x56, 0xFF);
    static readonly Color32 DirtEdge  = new Color32(0x6E, 0x52, 0x38, 0xFF);
    static readonly Color32 CloudLt   = new Color32(0xEA, 0xE4, 0xD3, 0xFF);
    static readonly Color32 CloudSh   = new Color32(0xBD, 0xC6, 0xD9, 0xFF);
    static readonly Color32 HeartRed  = new Color32(0xE6, 0x5A, 0x65, 0xFF);
    static readonly Color32 HeartHi   = new Color32(0xFF, 0x9E, 0xA6, 0xFF);
    static readonly Color32 HeartEmp  = new Color32(0x3D, 0x45, 0x60, 0xFF);
    static readonly Color32 WhitePx   = new Color32(0xFF, 0xFF, 0xFF, 0xFF);
    static readonly Color32 FrameBg   = new Color32(0x25, 0x2C, 0x45, 0xFF);
    static readonly Color32 FrameBd   = new Color32(0x56, 0x63, 0x8A, 0xFF);

    public static string GenerateAll()
    {
        Directory.CreateDirectory("Assets/Art/Signs");

        GenerateHero("Assets/Art/HeroIdle.png", hop: false);
        GenerateHero("Assets/Art/HeroHop.png",  hop: true);
        GenerateSignpost("Assets/Art/Signpost.png");
        GenerateTree("Assets/Art/Tree.png");
        GenerateCloud("Assets/Art/Cloud.png");
        GenerateGrassTile("Assets/Art/GrassTile.png");
        GeneratePathTile("Assets/Art/PathTile.png");
        GenerateHeart("Assets/Art/HeartFull.png",  full: true);
        GenerateHeart("Assets/Art/HeartEmpty.png", full: false);
        GenerateStar("Assets/Art/StarParticle.png");
        GenerateWhitePixel("Assets/Art/WhitePixel.png");
        GenerateUIFrame("Assets/Art/UIFrame.png");

        GenerateSignHello("Assets/Art/Signs/sign_hello.png");
        GenerateSignLove("Assets/Art/Signs/sign_love.png");
        GenerateSignYes("Assets/Art/Signs/sign_yes.png");
        GenerateSignNo("Assets/Art/Signs/sign_no.png");
        GenerateSignThankYou("Assets/Art/Signs/sign_thankyou.png");
        GenerateSignPlease("Assets/Art/Signs/sign_please.png");
        GenerateSignHelp("Assets/Art/Signs/sign_help.png");
        GenerateSignGood("Assets/Art/Signs/sign_good.png");
        GenerateSignPeace("Assets/Art/Signs/sign_peace.png");
        GenerateSignStop("Assets/Art/Signs/sign_stop.png");

        AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);

        // Configure crisp Point-filter pixel-art import settings on all generated sprites
        string[] guids = AssetDatabase.FindAssets("t:Texture2D", new[] { "Assets/Art" });
        int count = 0;
        foreach (string guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            var importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer == null) continue;

            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.filterMode = FilterMode.Point;
            importer.mipmapEnabled = false;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.spritePixelsPerUnit = 16;

            if (path.EndsWith("UIFrame.png", StringComparison.OrdinalIgnoreCase))
            {
                importer.spriteBorder = new Vector4(4, 4, 4, 4);
            }

            importer.SaveAndReimport();
            count++;
        }

        AssetDatabase.SaveAssets();
        return $"Generated and configured {count} crisp 16-PPU Point-filtered pixel sprites in Assets/Art";
    }

    static Color32[] NewCanvas(int w, int h)
    {
        var px = new Color32[w * h];
        for (int i = 0; i < px.Length; i++) px[i] = Trans;
        return px;
    }

    static void SetPx(Color32[] px, int w, int h, int x, int y, Color32 c)
    {
        if (x < 0 || x >= w || y < 0 || y >= h) return;
        px[y * w + x] = c;
    }

    static void FillRect(Color32[] px, int w, int h, int x0, int y0, int rw, int rh, Color32 c)
    {
        for (int y = y0; y < y0 + rh; y++)
            for (int x = x0; x < x0 + rw; x++)
                SetPx(px, w, h, x, y, c);
    }

    static void FillDisc(Color32[] px, int w, int h, int cx, int cy, int r, Color32 c)
    {
        for (int y = cy - r; y <= cy + r; y++)
            for (int x = cx - r; x <= cx + r; x++)
                if ((x - cx) * (x - cx) + (y - cy) * (y - cy) <= r * r)
                    SetPx(px, w, h, x, y, c);
    }

    static void DrawLine(Color32[] px, int w, int h, int x0, int y0, int x1, int y1, int thickness, Color32 c)
    {
        int steps = Mathf.Max(Mathf.Abs(x1 - x0), Mathf.Abs(y1 - y0)) * 2 + 1;
        for (int i = 0; i <= steps; i++)
        {
            float t = (float)i / steps;
            int x = Mathf.RoundToInt(Mathf.Lerp(x0, x1, t));
            int y = Mathf.RoundToInt(Mathf.Lerp(y0, y1, t));
            if (thickness <= 1) SetPx(px, w, h, x, y, c);
            else FillDisc(px, w, h, x, y, thickness - 1, c);
        }
    }

    static void ApplyOutline(Color32[] px, int w, int h, Color32 outlineColor)
    {
        var copy = (Color32[])px.Clone();
        int[] dx = { 1, -1, 0, 0 };
        int[] dy = { 0, 0, 1, -1 };
        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                if (copy[y * w + x].a != 0) continue;
                bool touches = false;
                for (int d = 0; d < 4; d++)
                {
                    int nx = x + dx[d];
                    int ny = y + dy[d];
                    if (nx >= 0 && nx < w && ny >= 0 && ny < h && copy[ny * w + nx].a > 0)
                    {
                        touches = true;
                        break;
                    }
                }
                if (touches) px[y * w + x] = outlineColor;
            }
        }
    }

    static void SavePng(string path, Color32[] px, int w, int h)
    {
        var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
        tex.SetPixels32(px);
        tex.Apply();
        File.WriteAllBytes(path, tex.EncodeToPNG());
        UnityEngine.Object.DestroyImmediate(tex);
    }

    static void GenerateHero(string path, bool hop)
    {
        int w = 24, h = 24;
        var px = NewCanvas(w, h);
        int dy = hop ? 2 : 0;

        // Boots
        FillRect(px, w, h, 8, 2 + (hop ? 1 : 0), 3, 2, WoodDark);
        FillRect(px, w, h, 13, 2 + (hop ? 1 : 0), 3, 2, WoodDark);

        // Coat body
        FillRect(px, w, h, 7, 4 + dy, 10, 7, HeroCoat);
        FillRect(px, w, h, 7, 4 + dy, 2, 7, HeroDark);

        // Arms (raised in hop!)
        if (hop)
        {
            FillRect(px, w, h, 4, 9 + dy, 3, 4, HeroCoat);
            FillRect(px, w, h, 17, 9 + dy, 3, 4, HeroCoat);
            FillRect(px, w, h, 4, 13 + dy, 2, 2, Skin);
            FillRect(px, w, h, 18, 13 + dy, 2, 2, Skin);
        }
        else
        {
            FillRect(px, w, h, 5, 5 + dy, 2, 5, HeroCoat);
            FillRect(px, w, h, 17, 5 + dy, 2, 5, HeroCoat);
            FillRect(px, w, h, 5, 4 + dy, 2, 2, Skin);
            FillRect(px, w, h, 17, 4 + dy, 2, 2, Skin);
        }

        // Cream Scarf
        FillRect(px, w, h, 7, 10 + dy, 10, 2, Scarf);
        FillRect(px, w, h, 13, 8 + dy, 3, 3, Scarf);

        // Head
        FillRect(px, w, h, 7, 12 + dy, 10, 7, Skin);
        // Hair & Cap
        FillRect(px, w, h, 7, 17 + dy, 10, 3, HeroCoat);
        FillRect(px, w, h, 9, 19 + dy, 7, 2, HeroCoat);
        FillRect(px, w, h, 15, 16 + dy, 3, 2, Gold); // Cap visor
        FillRect(px, w, h, 7, 14 + dy, 2, 3, Hair);

        // Eyes
        SetPx(px, w, h, 11, 15 + dy, Outline);
        SetPx(px, w, h, 11, 14 + dy, Outline);
        SetPx(px, w, h, 15, 15 + dy, Outline);
        SetPx(px, w, h, 15, 14 + dy, Outline);
        // Rosy cheeks
        SetPx(px, w, h, 10, 13 + dy, HeroCoat);
        SetPx(px, w, h, 16, 13 + dy, HeroCoat);

        ApplyOutline(px, w, h, Outline);
        SavePng(path, px, w, h);
    }

    static void GenerateSignpost(string path)
    {
        int w = 16, h = 24;
        var px = NewCanvas(w, h);
        FillRect(px, w, h, 7, 2, 2, 18, WoodDark);
        FillRect(px, w, h, 2, 12, 12, 7, Wood);
        FillRect(px, w, h, 3, 13, 10, 5, Scarf);
        FillRect(px, w, h, 5, 15, 6, 1, Gold);
        ApplyOutline(px, w, h, Outline);
        SavePng(path, px, w, h);
    }

    static void GenerateTree(string path)
    {
        int w = 24, h = 32;
        var px = NewCanvas(w, h);
        FillRect(px, w, h, 10, 2, 4, 11, WoodDark);
        FillRect(px, w, h, 11, 2, 2, 11, Wood);
        FillDisc(px, w, h, 12, 17, 7, TreeCrown);
        FillDisc(px, w, h, 9, 19, 5, TreeCrown);
        FillDisc(px, w, h, 15, 18, 5, TreeCrown);
        FillDisc(px, w, h, 12, 23, 5, TreeHi);
        ApplyOutline(px, w, h, Outline);
        SavePng(path, px, w, h);
    }

    static void GenerateCloud(string path)
    {
        int w = 32, h = 16;
        var px = NewCanvas(w, h);
        FillDisc(px, w, h, 10, 7, 4, CloudLt);
        FillDisc(px, w, h, 16, 9, 5, CloudLt);
        FillDisc(px, w, h, 22, 7, 4, CloudLt);
        FillRect(px, w, h, 7, 4, 18, 3, CloudSh);
        ApplyOutline(px, w, h, Outline);
        SavePng(path, px, w, h);
    }

    static void GenerateGrassTile(string path)
    {
        int w = 16, h = 16;
        var px = NewCanvas(w, h);
        FillRect(px, w, h, 0, 0, 16, 12, GrassBase);
        FillRect(px, w, h, 0, 12, 16, 4, GrassTop);
        // Grass tufts
        SetPx(px, w, h, 3, 10, GrassTop);
        SetPx(px, w, h, 11, 8, GrassTop);
        SetPx(px, w, h, 6, 5, GrassTop);
        SavePng(path, px, w, h);
    }

    static void GeneratePathTile(string path)
    {
        int w = 16, h = 16;
        var px = NewCanvas(w, h);
        FillRect(px, w, h, 0, 0, 16, 16, Dirt);
        FillRect(px, w, h, 0, 0, 16, 2, DirtEdge);
        FillRect(px, w, h, 0, 14, 16, 2, DirtEdge);
        SetPx(px, w, h, 4, 7, DirtEdge);
        SetPx(px, w, h, 12, 10, DirtEdge);
        SavePng(path, px, w, h);
    }

    static void GenerateHeart(string path, bool full)
    {
        int w = 12, h = 12;
        var px = NewCanvas(w, h);
        Color32 main = full ? HeartRed : HeartEmp;
        FillDisc(px, w, h, 4, 7, 2, main);
        FillDisc(px, w, h, 8, 7, 2, main);
        FillRect(px, w, h, 3, 5, 7, 2, main);
        FillRect(px, w, h, 4, 4, 5, 1, main);
        FillRect(px, w, h, 5, 3, 3, 1, main);
        SetPx(px, w, h, 6, 2, main);
        if (full)
        {
            SetPx(px, w, h, 3, 8, HeartHi);
            SetPx(px, w, h, 4, 8, HeartHi);
        }
        ApplyOutline(px, w, h, Outline);
        SavePng(path, px, w, h);
    }

    static void GenerateStar(string path)
    {
        int w = 8, h = 8;
        var px = NewCanvas(w, h);
        FillRect(px, w, h, 3, 1, 2, 6, Gold);
        FillRect(px, w, h, 1, 3, 6, 2, Gold);
        FillRect(px, w, h, 2, 2, 4, 4, Gold);
        SavePng(path, px, w, h);
    }

    static void GenerateWhitePixel(string path)
    {
        int w = 4, h = 4;
        var px = NewCanvas(w, h);
        FillRect(px, w, h, 0, 0, 4, 4, WhitePx);
        SavePng(path, px, w, h);
    }

    static void GenerateUIFrame(string path)
    {
        int w = 16, h = 16;
        var px = NewCanvas(w, h);
        FillRect(px, w, h, 0, 0, 16, 16, Outline);
        FillRect(px, w, h, 1, 1, 14, 14, FrameBd);
        FillRect(px, w, h, 2, 2, 12, 12, FrameBg);
        SavePng(path, px, w, h);
    }

    // --- Hand Sign Generators (32x32 crisp pixel art) ---
    static void DrawWristAndPalm(Color32[] px, int w, int h, int cx = 16, int cy = 11, int pw = 10, int ph = 9)
    {
        // Wrist
        FillRect(px, w, h, cx - 3, 2, 6, cy - 2, SkinShade);
        FillRect(px, w, h, cx - 2, 2, 4, cy - 2, Skin);
        // Palm
        FillRect(px, w, h, cx - pw / 2, cy - ph / 2, pw, ph, Skin);
        FillRect(px, w, h, cx - pw / 2, cy - ph / 2, pw, 2, SkinShade);
    }

    static void DrawFinger(Color32[] px, int w, int h, int x0, int y0, int x1, int y1)
    {
        DrawLine(px, w, h, x0, y0, x1, y1, 2, Skin);
        SetPx(px, w, h, x0, y0, SkinShade);
    }

    static void GenerateSignHello(string path)
    {
        int w = 32, h = 32;
        var px = NewCanvas(w, h);
        DrawWristAndPalm(px, w, h, 16, 11, 10, 9);
        // 5 spread fingers waving
        DrawFinger(px, w, h, 11, 11, 7, 16);   // Thumb
        DrawFinger(px, w, h, 12, 15, 10, 25);  // Index
        DrawFinger(px, w, h, 15, 15, 15, 27);  // Middle
        DrawFinger(px, w, h, 18, 15, 20, 25);  // Ring
        DrawFinger(px, w, h, 20, 14, 24, 21);  // Pinky
        // Wave motion arcs
        DrawLine(px, w, h, 4, 24, 6, 27, 1, Arrow);
        DrawLine(px, w, h, 26, 27, 28, 24, 1, Arrow);
        ApplyOutline(px, w, h, Outline);
        SavePng(path, px, w, h);
    }

    static void GenerateSignLove(string path)
    {
        int w = 32, h = 32;
        var px = NewCanvas(w, h);
        DrawWristAndPalm(px, w, h, 16, 11, 10, 9);
        // Thumb out, Index up, Pinky up, Middle & Ring folded!
        DrawFinger(px, w, h, 11, 12, 6, 15);   // Thumb out left
        DrawFinger(px, w, h, 13, 15, 13, 26);  // Index up
        DrawFinger(px, w, h, 20, 14, 22, 25);  // Pinky up
        // Folded middle & ring knuckles
        FillRect(px, w, h, 15, 12, 4, 4, SkinShade);
        // Little heart accent above!
        FillRect(px, w, h, 15, 24, 2, 2, HeartRed);
        FillRect(px, w, h, 18, 24, 2, 2, HeartRed);
        FillRect(px, w, h, 16, 23, 3, 1, HeartRed);
        ApplyOutline(px, w, h, Outline);
        SavePng(path, px, w, h);
    }

    static void GenerateSignYes(string path)
    {
        int w = 32, h = 32;
        var px = NewCanvas(w, h);
        // Closed fist nodding!
        FillRect(px, w, h, 13, 3, 6, 7, SkinShade);
        FillDisc(px, w, h, 16, 14, 6, Skin);
        FillRect(px, w, h, 11, 12, 10, 3, SkinShade); // Curled fingers crease
        FillRect(px, w, h, 10, 10, 4, 4, Skin);       // Thumb across front
        // Up/Down nod arrow on side
        DrawLine(px, w, h, 26, 11, 26, 21, 1, Arrow);
        SetPx(px, w, h, 25, 20, Arrow); SetPx(px, w, h, 27, 20, Arrow);
        SetPx(px, w, h, 25, 12, Arrow); SetPx(px, w, h, 27, 12, Arrow);
        ApplyOutline(px, w, h, Outline);
        SavePng(path, px, w, h);
    }

    static void GenerateSignNo(string path)
    {
        int w = 32, h = 32;
        var px = NewCanvas(w, h);
        DrawWristAndPalm(px, w, h, 13, 10, 8, 8);
        // Bird-beak pinch to the right
        DrawFinger(px, w, h, 14, 14, 23, 21); // Index + middle angled
        DrawFinger(px, w, h, 14, 13, 24, 19);
        DrawFinger(px, w, h, 15, 10, 23, 15); // Thumb meeting them
        // Pinch arrow
        DrawLine(px, w, h, 25, 19, 25, 16, 1, Arrow);
        ApplyOutline(px, w, h, Outline);
        SavePng(path, px, w, h);
    }

    static void GenerateSignThankYou(string path)
    {
        int w = 32, h = 32;
        var px = NewCanvas(w, h);
        // Small chin/smile reference at top-left + flat hand extending forward-right
        FillDisc(px, w, h, 10, 24, 4, SkinShade);
        SetPx(px, w, h, 9, 23, Outline); SetPx(px, w, h, 11, 23, Outline);
        // Flat hand moving forward from chin
        DrawLine(px, w, h, 11, 17, 23, 12, 3, Skin);
        DrawLine(px, w, h, 16, 19, 25, 16, 2, Skin);
        // Forward arrow
        DrawLine(px, w, h, 14, 9, 24, 6, 1, Arrow);
        SetPx(px, w, h, 23, 7, Arrow); SetPx(px, w, h, 23, 5, Arrow);
        ApplyOutline(px, w, h, Outline);
        SavePng(path, px, w, h);
    }

    static void GenerateSignPlease(string path)
    {
        int w = 32, h = 32;
        var px = NewCanvas(w, h);
        // Flat hand on chest + circular arrow
        DrawWristAndPalm(px, w, h, 16, 11, 10, 9);
        DrawFinger(px, w, h, 12, 15, 12, 22);
        DrawFinger(px, w, h, 15, 15, 15, 23);
        DrawFinger(px, w, h, 18, 15, 18, 22);
        DrawFinger(px, w, h, 20, 14, 20, 20);
        // Circular arrow cue on palm
        DrawLine(px, w, h, 13, 12, 19, 12, 1, Arrow);
        DrawLine(px, w, h, 19, 12, 19, 8, 1, Arrow);
        DrawLine(px, w, h, 19, 8, 13, 8, 1, Arrow);
        SetPx(px, w, h, 14, 9, Arrow); SetPx(px, w, h, 14, 7, Arrow);
        ApplyOutline(px, w, h, Outline);
        SavePng(path, px, w, h);
    }

    static void GenerateSignHelp(string path)
    {
        int w = 32, h = 32;
        var px = NewCanvas(w, h);
        // Flat supporting palm underneath
        FillRect(px, w, h, 6, 7, 20, 4, SkinShade);
        FillRect(px, w, h, 7, 8, 18, 3, Skin);
        // Fist + Thumbs up resting on top!
        FillDisc(px, w, h, 16, 15, 5, Skin);
        DrawFinger(px, w, h, 16, 18, 16, 26); // Thumb up
        // Upward lift arrow
        DrawLine(px, w, h, 27, 10, 27, 20, 1, Arrow);
        SetPx(px, w, h, 26, 19, Arrow); SetPx(px, w, h, 28, 19, Arrow);
        ApplyOutline(px, w, h, Outline);
        SavePng(path, px, w, h);
    }

    static void GenerateSignGood(string path)
    {
        int w = 32, h = 32;
        var px = NewCanvas(w, h);
        // Classic Big Thumbs-Up!
        FillRect(px, w, h, 10, 4, 6, 7, SkinShade);
        FillDisc(px, w, h, 16, 13, 6, Skin);
        FillRect(px, w, h, 17, 10, 5, 7, SkinShade); // Curled fingers
        DrawFinger(px, w, h, 15, 16, 15, 27);        // Tall thumb up!
        // Sparkles
        SetPx(px, w, h, 9, 25, Gold); SetPx(px, w, h, 22, 24, Gold);
        ApplyOutline(px, w, h, Outline);
        SavePng(path, px, w, h);
    }

    static void GenerateSignPeace(string path)
    {
        int w = 32, h = 32;
        var px = NewCanvas(w, h);
        DrawWristAndPalm(px, w, h, 16, 10, 9, 8);
        // V shape!
        DrawFinger(px, w, h, 14, 14, 10, 27);
        DrawFinger(px, w, h, 18, 14, 22, 27);
        // Folded thumb/ring/pinky
        FillRect(px, w, h, 12, 9, 8, 4, SkinShade);
        ApplyOutline(px, w, h, Outline);
        SavePng(path, px, w, h);
    }

    static void GenerateSignStop(string path)
    {
        int w = 32, h = 32;
        var px = NewCanvas(w, h);
        DrawWristAndPalm(px, w, h, 16, 10, 10, 9);
        // 4 upright fingers pressed together + tucked thumb
        DrawFinger(px, w, h, 12, 14, 12, 25);
        DrawFinger(px, w, h, 14, 14, 14, 27);
        DrawFinger(px, w, h, 17, 14, 17, 26);
        DrawFinger(px, w, h, 20, 14, 20, 23);
        DrawFinger(px, w, h, 11, 10, 14, 13); // Tucked thumb
        ApplyOutline(px, w, h, Outline);
        SavePng(path, px, w, h);
    }
}
