using System.Numerics;
using BosqueVivo;
using Raylib_cs;

internal static class Interfaz
{
    public static readonly Color Fondo = new(17, 32, 26, 255);
    public static readonly Color Panel = new(32, 50, 39, 255);
    public static readonly Color Tinta = new(234, 242, 227, 255);
    public static readonly Color Suave = new(155, 180, 161, 255);
    public static readonly Color Acento = new(156, 195, 123, 255);
    private static readonly Color Pista = new(55, 79, 61, 255);

    // Controles principales.
    public static readonly Rectangle Reiniciar = new(24, 836, 146, 44);
    public static readonly Rectangle Atras = new(182, 836, 134, 44);
    public static readonly Rectangle Avanzar = new(328, 836, 134, 44);
    public static readonly Rectangle Play = new(474, 836, 190, 44);
    public static readonly Rectangle BarraCantidad = new(46, 772, 596, 24);
    public static readonly Rectangle BarraSeca = new(704, 169, 448, 22);
    public static readonly Rectangle BarraTemp = new(704, 229, 448, 22);
    public static readonly Rectangle BarraVeg = new(704, 289, 448, 22);
    public static readonly Rectangle BarraX = new(704, 355, 278, 22);
    public static readonly Rectangle BarraY = new(704, 410, 278, 22);

    public static bool Pulsado(Rectangle r)
    {
        return Raylib.IsMouseButtonPressed(MouseButton.Left) && Raylib.CheckCollisionPointRec(Raylib.GetMousePosition(), r);
    }

    public static float LeerBarra(Rectangle r, float actual, float min, float max, bool habilitado, float precision = 1)
    {
        if (!habilitado || !Raylib.IsMouseButtonDown(MouseButton.Left)) return actual;
        Vector2 mouse = Raylib.GetMousePosition();
        if (!Raylib.CheckCollisionPointRec(mouse, r)) return actual;
        float valor = min + (max - min) * Math.Clamp((mouse.X - r.X) / r.Width, 0, 1);
        return Math.Clamp(MathF.Round(valor / precision) * precision, min, max);
    }

    private static void Caja(Rectangle r, Color color) => Raylib.DrawRectangleRounded(r, .12f, 8, color);
    private static void Texto(string s, int x, int y, int size, Color color) => Tipografia.Dibujar(s, x, y, size, color);

    private static void Boton(Rectangle r, string s, bool habilitado, bool principal = false)
    {
        Color color = principal ? Acento : Pista;
        if (!habilitado) color = new Color(38, 54, 44, 255);
        else if (Raylib.CheckCollisionPointRec(Raylib.GetMousePosition(), r)) color = Matematicas2D.Mezclar(color, Tinta, .15f);
        Caja(r, color);
        float ancho = Tipografia.Medir(s, 17);
        Texto(s, (int)(r.X + (r.Width - ancho) / 2), (int)(r.Y + (r.Height - 17) / 2), 17,
            !habilitado ? new Color(116, 137, 121, 255) : principal ? Fondo : Tinta);
    }

    private static void Barra(Rectangle r, string nombre, string valor, float actual, float min, float max, bool habilitado)
    {
        int x = (int)r.X, y = (int)r.Y, ancho = (int)r.Width;
        Color etiqueta = habilitado ? Suave : new Color(116, 137, 121, 255);
        Texto(nombre, x, y - 24, 17, etiqueta);
        Texto(valor, x + ancho - (int)Tipografia.Medir(valor, 17), y - 24, 17, habilitado ? Tinta : etiqueta);
        Raylib.DrawRectangle(x, y + 6, ancho, 6, Pista);
        int largo = (int)(ancho * Math.Clamp((actual - min) / (max - min), 0, 1));
        Raylib.DrawRectangle(x, y + 6, largo, 6, habilitado ? Acento : etiqueta);
        Raylib.DrawCircle(x + largo, y + 9, 6, habilitado ? Acento : etiqueta);
    }

    public static void Dibujar(Respuesta datos, Variables v, string estado, bool play, int cantidad)
    {
        Tipografia.Dibujar("Bosque Vivo", 24, 12, 44, Tinta, true);
        Color conexion = estado == "API conectada" ? Acento : Suave;
        Raylib.DrawCircle(960, 43, 5, conexion);
        Texto(estado, 976, 32, 17, conexion);
        Caja(new Rectangle(24, 91, 640, 727), Panel);
        Caja(new Rectangle(680, 91, 496, 727), Panel);
        Tipografia.Dibujar("Bosque", 44, 105, 25, Tinta, true);
        string paso = $"Paso {datos.Paso:00} / 10";
        Tipografia.Dibujar(paso, 642 - Tipografia.Medir(paso, 18), 110, 18, Acento);
        Leyenda(45, 704, Escena.Sano, "Sana");
        Leyenda(185, 704, Escena.Activo, "Activa");
        Leyenda(325, 704, Escena.Quemado, "Quemada");
        Leyenda(475, 704, Escena.Brote, "Recuperando");
        Raylib.DrawRectangle(44, 738, 600, 1, Pista);
        Barra(BarraCantidad, "Celdas de muestra", cantidad.ToString(), cantidad, 1, 20, true);
        Tipografia.Dibujar("Condiciones", 704, 105, 25, Tinta, true);
        Barra(BarraSeca, "Sequedad", $"{v.Sequedad:0}%", v.Sequedad, 0, 100, true);
        Barra(BarraTemp, "Temperatura", $"{v.Temperatura:0} °C", v.Temperatura, -10, 50, true);
        Barra(BarraVeg, "Vegetación", $"{v.Vegetacion:0}%", v.Vegetacion, 0, 100, true);
        Barra(BarraX, "Viento X", $"{v.Viento.X:0.0}", v.Viento.X, -1, 1, true);
        Barra(BarraY, "Viento Y", $"{v.Viento.Y:0.0}", v.Viento.Y, -1, 1, true);
        DibujarViento(datos.Visual.Direccion);
        Raylib.DrawRectangle(704, 478, 448, 1, Pista);
        Tipografia.Dibujar("Estado del bosque", 704, 521, 23, Tinta, true);
        Estadisticas(datos);
        Texto($"Intensidad gráfica: {datos.Visual.Intensidad:0}%", 704, 744, 17, Suave);
        Texto("Muestras didácticas", 704, 779, 15, Suave);
        Boton(Reiniciar, "Reiniciar", true);
        Boton(Atras, "Anterior", datos.Paso > 0);
        Boton(Avanzar, "Siguiente", datos.Paso < 10);
        Boton(Play, play ? "Pausar" : "Reproducir", true, true);
    }

    private static void Leyenda(int x, int y, Color color, string nombre)
    {
        Raylib.DrawRectangle(x, y + 1, 14, 14, color);
        Texto(nombre, x + 20, y, 16, Tinta);
    }

    private static void DibujarViento(Viento viento)
    {
        Vector2 centro = new(1075, 377);
        Raylib.DrawCircleV(centro, 41, Fondo);
        Raylib.DrawCircleLines(1075, 377, 40, Suave);
        Texto("N", 1070, 324, 13, Suave);
        Texto("S", 1070, 420, 13, Suave);
        Vector2 dir = Matematicas2D.VientoAPantalla(viento.X, viento.Y);
        if (dir == Vector2.Zero)
        {
            Raylib.DrawCircleV(centro, 5, Acento);
            return;
        }
        Vector2 punta = centro + dir * 32;
        Vector2 lateral = new(-dir.Y, dir.X);
        Raylib.DrawLineEx(centro, punta, 3, Acento);
        Raylib.DrawLineEx(punta, punta - dir * 11 + lateral * 7, 3, Acento);
        Raylib.DrawLineEx(punta, punta - dir * 11 - lateral * 7, 3, Acento);
    }

    private static void Estadisticas(Respuesta datos)
    {
        int sana = 0, activa = 0, quemada = 0, recuperando = 0;
        foreach (Celda c in datos.Resultado.Celdas)
        {
            if (c.Estado == "sana") sana++;
            else if (c.Estado == "fuego") activa++;
            else if (c.Estado == "quemada") quemada++;
            else if (c.Estado == "recuperando") recuperando++;
        }
        int total = datos.Resultado.Celdas.Length;
        Tarjeta(704, 560, "Sana", sana, total, Acento);
        Tarjeta(932, 560, "Activa", activa, total, new Color(239, 185, 91, 255));
        Tarjeta(704, 642, "Quemada", quemada, total, Suave);
        Tarjeta(932, 642, "Recuperando", recuperando, total, Acento);
    }
    private static void Tarjeta(int x, int y, string titulo, int cantidad, int total, Color color)
    {
        Caja(new Rectangle(x, y, 220, 72), Fondo);
        Texto(titulo, x + 14, y + 9, 16, Suave);
        Tipografia.Dibujar($"{cantidad * 100f / total:0}%", x + 14, y + 29, 28, color, true);
    }
}
