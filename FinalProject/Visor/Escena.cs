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

    // Los parámetros se traducen a color, tamaño y orientación, no a reglas de incendio.
    private static Color Terreno(string estado, float sequedad, float temperatura)
    {
        if (estado == "fuego" || estado == "quemada") return ColorEstado(estado);
        float seca = sequedad / 100f;
        Color verde = estado == "recuperando" ? Brote : new Color(38, 113, 78, 255);
        Color color = Matematicas2D.Mezclar(verde, new Color(172, 121, 51, 255), seca);
        // Una capa ambiental fría o cálida, independiente del estado.
        float temp = (temperatura + 10) / 60f;
        Color ambiente = Matematicas2D.Mezclar(new Color(47, 122, 190, 255), new Color(231, 146, 65, 255), temp);
        return Matematicas2D.Mezclar(color, ambiente, .30f);
    }

    public static void Dibujar(Respuesta datos, Respuesta anterior, float t, Foco? foco)
    {
        float seca = datos.Variables.Sequedad / 100f;
        float temp = (datos.Variables.Temperatura + 10) / 60f;
        float vegetacion = datos.Variables.Vegetacion / 100f;
        Color ambiente = Matematicas2D.Mezclar(new Color(65, 155, 233, 255), new Color(255, 151, 54, 255), temp);
        Raylib.DrawRectangle(X - 5, Y - 5, Lado + 10, Lado + 10, ambiente);
        int tam = Math.Min(Lado / datos.Filas, Lado / datos.Columnas);
        for (int i = 0; i < datos.Resultado.Celdas.Length; i++)
        {
            Celda celda = datos.Resultado.Celdas[i];
            Celda previa = anterior.Resultado.Celdas[i];
            int x = X + celda.Columna * tam;
            int y = Y + celda.Fila * tam;
            Color color = Matematicas2D.Mezclar(Terreno(previa.Estado, datos.Variables.Sequedad, datos.Variables.Temperatura),
                Terreno(celda.Estado, datos.Variables.Sequedad, datos.Variables.Temperatura), t);
            Raylib.DrawRectangle(x + 1, y + 1, tam - 2, tam - 2, color);
            Vector2 centro = new(x + tam / 2f, y + tam * .84f);
            float recuperacion = Matematicas2D.Lerp(previa.Recuperacion, celda.Recuperacion, t);
            if (celda.Estado == "sana" || celda.Estado == "recuperando")
            {
                float factor = tam / 54f * recuperacion / 100f * vegetacion;
                DibujarArbol(centro, factor, i, seca, temp);
            }
            else if (celda.Estado == "quemada")
            {
                Raylib.DrawLineEx(centro, centro + new Vector2(0, -tam * .48f), 4, new Color(40, 37, 33, 255));
                Raylib.DrawLineEx(centro + new Vector2(0, -tam * .28f), centro + new Vector2(-tam * .16f, -tam * .40f), 3, new Color(40, 37, 33, 255));
            }
            else if (celda.Estado == "fuego")
            {
                // Marcador gráfico abstracto, de tamaño fijo.
                float radio = tam * (.12f + .16f * datos.Visual.Intensidad / 100f);
                Raylib.DrawCircleV(centro - new Vector2(0, tam * .31f), radio, new Color(239, 185, 91, 255));
                Raylib.DrawCircleV(centro - new Vector2(0, tam * .31f), radio * .42f, new Color(255, 225, 153, 255));
            }
            if (celda.Estado == "recuperando")
                Tipografia.Dibujar($"{recuperacion:0}%", x + 4, y + 3, 12, Interfaz.Tinta);
        }
        DibujarVectores(datos.Visual.Direccion, tam);
    }

    // Flechas de orientación superpuestas al mapa; no mueven ni cambian celdas.
    private static void DibujarVectores(Viento viento, int tam)
    {
        Vector2 dir = Matematicas2D.VientoAPantalla(viento.X, viento.Y);
        if (dir == Vector2.Zero) return;
        float magnitud = Math.Min(1f, new Vector2(viento.X, viento.Y).Length());
        Vector2 lateral = new(-dir.Y, dir.X);
        float largo = tam * (.22f + .53f * magnitud);
        Color color = new(198, 240, 255, 230);
        for (int fila = 1; fila < 10; fila += 3)
        {
            for (int columna = 1; columna < 10; columna += 3)
            {
                Vector2 centro = new(X + (columna + .5f) * tam, Y + (fila + .5f) * tam);
                Vector2 punta = centro + dir * largo / 2;
                Raylib.DrawLineEx(centro - dir * largo / 2, punta, 3, color);
                Raylib.DrawLineEx(punta, punta - dir * 8 + lateral * 5, 3, color);
                Raylib.DrawLineEx(punta, punta - dir * 8 - lateral * 5, 3, color);
            }
        }
    }

    private static void DibujarArbol(Vector2 baseArbol, float factor, int i, float seca, float temp)
    {
        if (factor <= .01f) return;
        Vector2 P(float x, float y) => Matematicas2D.Escalar(new Vector2(x, y), baseArbol, factor);
        Raylib.DrawEllipse((int)baseArbol.X + 3, (int)baseArbol.Y, 15 * factor, 4 * factor, new Color(31, 63, 42, 255));
        Raylib.DrawLineEx(P(0, 0), P(0, -16), Math.Max(1, 5 * factor), new Color(129, 93, 57, 255));
        Color hojas = i % 3 == 0 ? new Color(139, 199, 116, 255) : new Color(83, 174, 95, 255);
        hojas = Matematicas2D.Mezclar(hojas, new Color(234, 192, 74, 255), seca);
        Color sombra = Matematicas2D.Mezclar(new Color(30, 73, 45, 255), new Color(127, 85, 31, 255), seca);
        Color lado = Matematicas2D.Mezclar(new Color(77, 124, 70, 255), new Color(190, 135, 43, 255), seca);
        Color luz = Matematicas2D.Mezclar(new Color(95, 160, 218, 255), new Color(255, 186, 92, 255), temp);
        hojas = Matematicas2D.Mezclar(hojas, luz, .22f);
        Raylib.DrawTriangle(P(0, -36), P(-19, -5), P(19, -5), sombra);
        Raylib.DrawTriangle(P(0, -42), P(-14, -15), P(14, -15), hojas);
        Raylib.DrawTriangle(P(0, -42), P(0, -15), P(14, -15), lado);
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
