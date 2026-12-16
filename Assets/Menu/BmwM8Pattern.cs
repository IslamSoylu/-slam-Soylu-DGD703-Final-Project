using UnityEngine;

internal static class BmwM8Pattern
{
    // Rows and palette sampled from BMW_M8_Piksel_Boyama.png.
    internal static readonly string[] Rows =
    {
        "..........................15555551..............",
        ".....................1566666667766651...........",
        "...................1522332111112575562222.......",
        "..................252233221111216262222212......",
        "..............122512233221111115552111122211....",
        ".............122512232211111111623443211157651..",
        ".......5578866666666677666677771112222666667882.",
        "....56677666667778888776655556665155776588887722",
        "...666766667788876678555667777777688887677767775",
        "..2666664667776677887667776518838887776555565127",
        ".42333335666667712333444651221727765555555652332",
        ".33121213311111313412431713332525555555566513132",
        "572121212112121273333677123113225555677866123123",
        "122223332212121327888775232113225677888655123413",
        "111156666233332622225765131213267776555555121232",
        ".11654443256672232222551231423255555566775123321",
        ".1551211122217612121255123212325556686555212221.",
        "266652121212157112121551231132166555111...1111..",
        "122155666676656766665651233322111...............",
        "...11122221112222225521122221...................",
        "......................111111...................."
    };

    internal static readonly Color32[] Palette =
    {
        new(17, 27, 43, 255), new(55, 68, 86, 255),
        new(145, 162, 182, 255), new(225, 238, 249, 255),
        new(24, 53, 129, 255), new(36, 82, 189, 255),
        new(56, 124, 236, 255), new(146, 187, 255, 255)
    };

    internal static int Width => Rows[0].Length;
    internal static int Height => Rows.Length;
    internal static int NumberAt(int x, int y) => Rows[y][x] == '.' ? 0 : Rows[y][x] - '0';

    internal static Texture2D CreatePreview()
    {
        var texture = new Texture2D(Width, Height, TextureFormat.RGBA32, false)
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
        texture.SetPixels32(colors);
        texture.Apply();
        return texture;
    }
}
