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

    public static readonly Rectangle Api = new(24, 756, 126, 42);
    public static readonly Rectangle Mock = new(160, 756, 150, 42);
    public static readonly Rectangle Reiniciar = new(330, 756, 130, 42);
    public static readonly Rectangle Atras = new(470, 756, 90, 42);
    public static readonly Rectangle Avanzar = new(570, 756, 120, 42);
    public static readonly Rectangle Play = new(700, 756, 155, 42);
    public static readonly Rectangle Aplicar = new(1018, 450, 138, 36);
    public static readonly Rectangle BarraSeca = new(704, 169, 448, 18);
    public static readonly Rectangle BarraTemp = new(704, 229, 448, 18);
    public static readonly Rectangle BarraVeg = new(704, 289, 448, 18);
    public static readonly Rectangle BarraX = new(704, 355, 278, 18);
    public static readonly Rectangle BarraY = new(704, 410, 278, 18);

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
    private static void Texto(string s, int x, int y, int size, Color color) => Raylib.DrawText(s, x, y, size, color);

    private static void Boton(Rectangle r, string s, bool habilitado, bool principal = false)
    {
        Color color = principal ? Acento : Pista;
        if (!habilitado) color = Panel;
        else if (Raylib.CheckCollisionPointRec(Raylib.GetMousePosition(), r)) color = Matematicas2D.Mezclar(color, Tinta, .15f);
        Caja(r, color);
        int ancho = Raylib.MeasureText(s, 17);
        Texto(s, (int)(r.X + (r.Width - ancho) / 2), (int)(r.Y + (r.Height - 17) / 2), 17,
            !habilitado ? Suave : principal ? Fondo : Tinta);
    }

    private static void Barra(Rectangle r, string nombre, string valor, float actual, float min, float max, bool habilitado)
    {
        int x = (int)r.X, y = (int)r.Y, ancho = (int)r.Width;
        Texto(nombre, x, y - 24, 17, Suave);
        Texto(valor, x + ancho - Raylib.MeasureText(valor, 17), y - 24, 17, Tinta);
        Raylib.DrawRectangle(x, y + 6, ancho, 6, Pista);
        int largo = (int)(ancho * Math.Clamp((actual - min) / (max - min), 0, 1));
        Raylib.DrawRectangle(x, y + 6, largo, 6, habilitado ? Acento : Suave);
        Raylib.DrawCircle(x + largo, y + 9, 6, habilitado ? Acento : Suave);
    }

    public static void Dibujar(Respuesta? datos, Variables? v, string estado, string origen, string aviso, bool ocupado, bool local, bool play, bool respaldoDisponible)
    {
        Texto("BOSQUE VIVO", 24, 18, 32, Tinta);
        Texto("SISTEMAS VIVOS  /  Visor didactico de recuperacion", 26, 55, 17, Suave);
        Caja(new Rectangle(918, 20, 258, 47), Panel);
        Texto(estado + "  |  " + origen, 930, 35, 16, estado == "Error" ? new Color(240, 162, 103, 255) : Acento);
        Caja(new Rectangle(24, 91, 640, 647), Panel);
        Caja(new Rectangle(680, 91, 496, 647), Panel);
        Texto("Mapa del bosque", 44, 108, 23, Tinta);
        Texto(datos == null ? "--" : $"PASO {datos.Paso:00} / 10", 486, 111, 19, Acento);
        Leyenda(45, 704, Escena.Sano, "Sana");
        Leyenda(170, 704, Escena.Activo, "Activa");
        Leyenda(295, 704, Escena.Quemado, "Quemada");
        Leyenda(440, 704, Escena.Brote, "Recuperando");
        Texto("Condiciones", 704, 109, 23, Tinta);
        bool editar = datos != null && !ocupado && !local && !play;
        if (v != null)
        {
            Barra(BarraSeca, "Sequedad", $"{v.Sequedad:0}%", v.Sequedad, 0, 100, editar);
            Barra(BarraTemp, "Temperatura", $"{v.Temperatura:0} C", v.Temperatura, -10, 50, editar);
            Barra(BarraVeg, "Vegetacion", $"{v.Vegetacion:0}%", v.Vegetacion, 0, 100, editar);
            Barra(BarraX, "Viento X", $"{v.Viento.X:0.0}", v.Viento.X, -1, 1, editar);
            Barra(BarraY, "Viento Y", $"{v.Viento.Y:0.0}", v.Viento.Y, -1, 1, editar);
        }
        if (datos != null)
        {
            DibujarViento(datos.Visual.Direccion);
            Texto("Flecha: dato recibido", 992, 433, 13, Suave);
            Texto(local ? "Respaldo: controles bloqueados" : "Editar y aplicar / avanzar", 704, 456, 15, Suave);
            Boton(Aplicar, "Aplicar", editar, true);
            Raylib.DrawRectangle(704, 496, 448, 1, Pista);
            Texto("Respuesta del servidor / archivo", 704, 508, 18, Tinta);
            Texto($"Indice visual: {datos.Resultado.Riesgo:0}   Intensidad: {datos.Visual.Intensidad:0}", 704, 537, 17, Suave);
            Estadisticas(datos);
            Texto("Secuencia didactica, no predice incendios.", 704, 696, 15, Suave);
            if (!local) Texto("Clic en el mapa: seleccionar marcador.", 704, 716, 14, Suave);
        }
        bool listo = datos != null && !ocupado;
        Boton(Api, "API local", !ocupado);
        Boton(Mock, "Respaldo JSON", !ocupado && respaldoDisponible);
        Boton(Reiniciar, "Reiniciar", listo);
        Boton(Atras, "Anterior", listo && datos!.Paso > 0);
        Boton(Avanzar, "Avanzar", listo && datos!.Paso < 10);
        Boton(Play, play ? "Pausar" : "Reproducir", play || (listo && datos!.Paso < 10), true);
        string corto = aviso;
        while (corto.Length > 0 && Raylib.MeasureText(corto, 14) > 296) corto = corto[..^1];
        Texto(corto, 875, 769, 14, Suave);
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
        Tarjeta(704, 568, "Sana", sana, total, Acento);
        Tarjeta(932, 568, "Activa", activa, total, new Color(239, 185, 91, 255));
        Tarjeta(704, 627, "Quemada", quemada, total, Suave);
        Tarjeta(932, 627, "Recuperando", recuperando, total, Acento);
    }
    private static void Tarjeta(int x, int y, string titulo, int cantidad, int total, Color color)
    {
        Caja(new Rectangle(x, y, 220, 51), Fondo);
        Texto(titulo, x + 10, y + 7, 15, Suave);
        Texto($"{cantidad * 100f / total:0}%", x + 10, y + 25, 20, color);
    }
}
