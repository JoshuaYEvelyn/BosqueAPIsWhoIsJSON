using System.Numerics;
using Raylib_cs;

internal static class Matematicas2D
{
    // 1. Vectores: el mundo tiene Y hacia arriba; la pantalla, hacia abajo.
    public static Vector2 VientoAPantalla(float x, float y)
    {
        Vector2 direccion = new Vector2(x, -y);
        if (direccion.LengthSquared() == 0) return Vector2.Zero;
        return Vector2.Normalize(direccion);
    }

    // 2. Escalamiento: la base del arbol no se mueve al cambiar su tamano.
    public static Vector2 Escalar(Vector2 punto, Vector2 baseArbol, float factor)
    {
        return baseArbol + punto * factor;
    }

    // 3. Interpolacion lineal: t=0 es el anterior, t=1 es el nuevo.
    public static float Lerp(float anterior, float nuevo, float t)
    {
        return anterior + (nuevo - anterior) * Math.Clamp(t, 0f, 1f);
    }

    public static Color Mezclar(Color a, Color b, float t)
    {
        return new Color((int)Lerp(a.R, b.R, t), (int)Lerp(a.G, b.G, t),
            (int)Lerp(a.B, b.B, t), 255);
    }
}
