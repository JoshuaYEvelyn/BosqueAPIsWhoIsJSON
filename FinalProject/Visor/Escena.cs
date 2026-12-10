using System.Numerics;
using BosqueVivo;
using Raylib_cs;

internal static class Escena
{
    public static readonly Color Sano = new(65, 111, 73, 255);
    public static readonly Color Activo = new(167, 104, 52, 255);
    public static readonly Color Quemado = new(74, 69, 62, 255);
    public static readonly Color Brote = new(115, 139, 76, 255);
    public const int X = 64, Y = 146, Lado = 540;

    public static Color ColorEstado(string estado)
    {
        if (estado == "fuego") return Activo;
        if (estado == "quemada") return Quemado;
        if (estado == "recuperando") return Brote;
        return Sano;
    }

    public static void Dibujar(Respuesta? datos, Respuesta? anterior, float t, Foco? foco)
    {
        Raylib.DrawRectangle(X - 5, Y - 5, Lado + 10, Lado + 10, new Color(13, 31, 24, 255));
        if (datos == null)
        {
            Raylib.DrawText("Sin datos. Conecta la API o usa el respaldo.", X + 30, Y + 245, 19, Interfaz.Suave);
            return;
        }
        int tam = Math.Min(Lado / datos.Filas, Lado / datos.Columnas);
        for (int i = 0; i < datos.Resultado.Celdas.Length; i++)
        {
            Celda celda = datos.Resultado.Celdas[i];
            Celda previa = celda;
            if (anterior != null && anterior.Filas == datos.Filas && anterior.Columnas == datos.Columnas)
                previa = anterior.Resultado.Celdas[i];
            int x = X + celda.Columna * tam;
            int y = Y + celda.Fila * tam;
            Color color = Matematicas2D.Mezclar(ColorEstado(previa.Estado), ColorEstado(celda.Estado), t);
            Raylib.DrawRectangle(x + 1, y + 1, tam - 2, tam - 2, color);
            Vector2 centro = new(x + tam / 2f, y + tam * .84f);
            float recuperacion = Matematicas2D.Lerp(previa.Recuperacion, celda.Recuperacion, t);
            if (celda.Estado == "sana" || celda.Estado == "recuperando")
            {
                DibujarArbol(centro, tam / 54f * recuperacion / 100f, i);
            }
            else if (celda.Estado == "quemada")
            {
                Raylib.DrawLineEx(centro, centro + new Vector2(0, -tam * .48f), 4, new Color(40, 37, 33, 255));
                Raylib.DrawLineEx(centro + new Vector2(0, -tam * .28f), centro + new Vector2(-tam * .16f, -tam * .40f), 3, new Color(40, 37, 33, 255));
            }
            else if (celda.Estado == "fuego")
            {
                // Marcador abstracto de estado, no una simulacion fisica.
                float radio = tam * (.15f + .10f * datos.Visual.Intensidad / 100f);
                Raylib.DrawCircleV(centro - new Vector2(0, tam * .31f), radio, new Color(239, 185, 91, 255));
                Raylib.DrawCircleV(centro - new Vector2(0, tam * .31f), radio * .42f, new Color(255, 225, 153, 255));
            }
            if (celda.Estado == "recuperando")
                Raylib.DrawText($"{recuperacion:0}%", x + 4, y + 3, 12, Interfaz.Tinta);
            if (foco != null && foco.Fila == celda.Fila && foco.Columna == celda.Columna)
                Raylib.DrawRectangleLines(x + 2, y + 2, tam - 4, tam - 4, Color.RayWhite);
        }
    }

    private static void DibujarArbol(Vector2 baseArbol, float factor, int i)
    {
        if (factor <= 0) return;
        Vector2 P(float x, float y) => Matematicas2D.Escalar(new Vector2(x, y), baseArbol, factor);
        Raylib.DrawEllipse((int)baseArbol.X + 3, (int)baseArbol.Y, 15 * factor, 4 * factor, new Color(31, 63, 42, 255));
        Raylib.DrawLineEx(P(0, 0), P(0, -16), Math.Max(1, 5 * factor), new Color(129, 93, 57, 255));
        Color hojas = i % 3 == 0 ? new Color(139, 176, 107, 255) : new Color(108, 157, 91, 255);
        Raylib.DrawTriangle(P(0, -36), P(-19, -5), P(19, -5), new Color(30, 73, 45, 255));
        Raylib.DrawTriangle(P(0, -42), P(-14, -15), P(14, -15), hojas);
        Raylib.DrawTriangle(P(0, -42), P(0, -15), P(14, -15), new Color(77, 124, 70, 255));
    }

    public static Foco? CeldaSeleccionada(Respuesta datos)
    {
        Vector2 mouse = Raylib.GetMousePosition();
        int tam = Math.Min(Lado / datos.Filas, Lado / datos.Columnas);
        if (mouse.X < X || mouse.Y < Y || mouse.X >= X + tam * datos.Columnas || mouse.Y >= Y + tam * datos.Filas)
            return null;
        return new Foco((int)(mouse.Y - Y) / tam, (int)(mouse.X - X) / tam);
    }
}
