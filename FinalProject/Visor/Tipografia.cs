using System.Numerics;
using Raylib_cs;

internal static class Tipografia
{
    private static Font regular;
    private static Font titulo;
    private static uint idPredeterminado;

    // Se carga una sola vez, después de abrir la ventana.
    public static void Cargar()
    {
        Font predeterminada = Raylib.GetFontDefault();
        idPredeterminado = predeterminada.Texture.Id;
        string carpeta = Path.Combine(AppContext.BaseDirectory, "assets", "fonts");
        string windows = Environment.GetFolderPath(Environment.SpecialFolder.Windows);
        regular = CargarFuente(Path.Combine(carpeta, "Poppins-Regular.ttf"),
            Path.Combine(windows, "Fonts", "segoeui.ttf"), predeterminada);
        titulo = CargarFuente(Path.Combine(carpeta, "Poppins-SemiBold.ttf"),
            Path.Combine(windows, "Fonts", "seguisb.ttf"), regular);
    }

    private static Font CargarFuente(string ruta, string alternativa, Font respaldo)
    {
        // Incluye caracteres latinos, acentos, eñes y símbolo de grados.
        int[] caracteres = Enumerable.Range(32, 224).ToArray();
        foreach (string archivo in new[] { ruta, alternativa })
        {
            if (!File.Exists(archivo)) continue;
            try
            {
                Font fuente = Raylib.LoadFontFromMemory(".ttf", File.ReadAllBytes(archivo),
                    64, caracteres, caracteres.Length);
                if (fuente.Texture.Id != 0 && fuente.Texture.Id != idPredeterminado)
                {
                    Raylib.SetTextureFilter(fuente.Texture, TextureFilter.Bilinear);
                    return fuente;
                }
            }
            catch (IOException error) { Console.WriteLine(error.Message); }
        }
        return respaldo;
    }

    public static void Dibujar(string texto, float x, float y, float tam, Color color, bool negrita = false)
    {
        Raylib.DrawTextEx(negrita ? titulo : regular, texto, new Vector2(x, y), tam, .5f, color);
    }

    public static float Medir(string texto, float tam, bool negrita = false)
    {
        return Raylib.MeasureTextEx(negrita ? titulo : regular, texto, tam, .5f).X;
    }

    public static void Liberar()
    {
        if (titulo.Texture.Id != 0 && titulo.Texture.Id != idPredeterminado && titulo.Texture.Id != regular.Texture.Id)
            Raylib.UnloadFont(titulo);
        if (regular.Texture.Id != 0 && regular.Texture.Id != idPredeterminado)
            Raylib.UnloadFont(regular);
    }
}
