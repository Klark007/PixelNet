public class PixelGrid {
    public int Width;
    public int Height;

    public string[,] Pixels;

    public PixelGrid(int w, int h) {
        Width = w;
        Height = h;
        Pixels = new string[Width, Height];

        for (int x = 0; x < Width; x++)
            for (int y = 0; y < Height; y++)
                Pixels[x, y] = "#ffffff";
    }
}