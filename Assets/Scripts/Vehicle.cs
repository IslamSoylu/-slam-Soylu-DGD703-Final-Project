using System.Linq;
using UnityEngine;

internal sealed class Vehicle
{
    internal readonly string Id;
    internal readonly string Name;
    internal readonly Color32[] Palette;
    private readonly string[] rows;
    private Texture2D preview;

    internal Vehicle(string id, string name, string[] palette, string[] rows)
    {
        Id = id;
        Name = name;
        this.rows = rows;
        Palette = palette.Select(hex => ColorUtility.TryParseHtmlString(hex, out var color) ? (Color32)color : default).ToArray();
        CellCount = rows.Sum(row => row.Count(cell => cell != '.'));
    }

    internal int Width => rows[0].Length;
    internal int Height => rows.Length;
    internal int CellCount { get; }
    internal string SaveKey => $"PixelGarage.{Id}.Paint.v1";
    internal int NumberAt(int x, int y) => rows[y][x] == '.' ? 0 : rows[y][x] - '0';

    internal int PaintedCount()
    {
        string saved = PlayerPrefs.GetString(SaveKey);
        if (saved.Length != Width * Height)
            return 0;

        int count = 0;
        for (int i = 0; i < saved.Length; i++)
            if (saved[i] == '1' && NumberAt(i % Width, i / Width) != 0)
                count++;
        return count;
    }

    internal Texture2D Preview()
    {
        if (preview != null)
            return preview;

        preview = new Texture2D(Width, Height, TextureFormat.RGBA32, false)
        {
            filterMode = FilterMode.Point,
            wrapMode = TextureWrapMode.Clamp
        };
        var colors = new Color32[Width * Height];
        for (int y = 0; y < Height; y++)
        for (int x = 0; x < Width; x++)
        {
            int number = NumberAt(x, y);
            if (number > 0)
                colors[(Height - 1 - y) * Width + x] = Palette[number - 1];
        }
        preview.SetPixels32(colors);
        preview.Apply();
        return preview;
    }
}