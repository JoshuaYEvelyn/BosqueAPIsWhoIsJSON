using BosqueVivo;

// Cuadros sinteticos para probar colores, escala y animacion.
// No se consulta la API ni se calcula propagacion.
internal static class VistaPrueba
{
    public static Respuesta Crear(Respuesta plantilla, int paso, int cantidad, Variables variables)
    {
        cantidad = Math.Clamp(cantidad, 1, 20);
        Celda[] celdas = new Celda[plantilla.Filas * plantilla.Columnas];
        string estadoPrueba = "sana";
        float recuperacion = 100;

        if (paso >= 1 && paso <= 3)
        {
            estadoPrueba = "fuego";
            recuperacion = 0;
        }
        else if (paso == 4)
        {
            estadoPrueba = "quemada";
            recuperacion = 0;
        }
        else if (paso >= 5 && paso <= 8)
        {
            estadoPrueba = "recuperando";
            recuperacion = (paso - 4) * 20;
        }

        for (int i = 0; i < celdas.Length; i++)
        {
            // Seleccion fija de muestras graficas, ajena al viento o temperatura.
            bool muestra = (i * 37) % 100 < cantidad;
            string estado = muestra ? estadoPrueba : "sana";
            float progreso = muestra ? recuperacion : 100;
            celdas[i] = new Celda(i / plantilla.Columnas, i % plantilla.Columnas, estado, progreso);
        }

        float intensidadGrafica = estadoPrueba == "fuego" ? 50 : 0;
        return new Respuesta("ok", "prueba-visual", "bosque", paso, plantilla.Filas, plantilla.Columnas,
            variables, new Resultado(0, celdas),
            new Visual(intensidadGrafica, variables.Viento));
    }
}
