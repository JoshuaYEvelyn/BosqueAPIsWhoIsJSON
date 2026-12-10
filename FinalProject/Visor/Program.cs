using BosqueVivo;
using Raylib_cs;
using System.Text.Json;

using BosqueApi api = new();
// El JSON guardado es la plantilla del modo sin servidor.
string ruta = Path.Combine(AppContext.BaseDirectory, "mock-pasos.json");
Respuesta[] respaldo = JsonSerializer.Deserialize<Respuesta[]>(File.ReadAllText(ruta), BosqueApi.Json)
    ?? throw new InvalidDataException("No hay respaldo JSON.");
Respuesta plantilla = respaldo[0];
Variables controles = plantilla.Variables;
int cantidad = 12, paso = 0;
Respuesta escena = VistaPrueba.Crear(plantilla, paso, cantidad, controles);
Respuesta anterior = escena;
Task<Respuesta>? pendiente = null;
Peticion? enviada = null;
float transicion = 1, reloj = 0, espera = 0, reintento = 0;
bool reproduciendo = false, cambio = true;
string estado = "Vista local";

Raylib.InitWindow(1200, 900, "Bosque Vivo");
Tipografia.Cargar();
Raylib.SetTargetFPS(60);
try
{
    while (!Raylib.WindowShouldClose())
    {
        float dt = Raylib.GetFrameTime();
        transicion = Math.Min(1, transicion + dt / .35f);
        reloj += dt;
        espera += dt;
        reintento = Math.Max(0, reintento - dt);

        // El usuario puede editar todas las barras, incluso sin conexión.
        Variables nuevas = new(
            Interfaz.LeerBarra(Interfaz.BarraSeca, controles.Sequedad, 0, 100, true),
            Interfaz.LeerBarra(Interfaz.BarraTemp, controles.Temperatura, -10, 50, true),
            Interfaz.LeerBarra(Interfaz.BarraVeg, controles.Vegetacion, 0, 100, true),
            new Viento(Interfaz.LeerBarra(Interfaz.BarraX, controles.Viento.X, -1, 1, true, .1f),
                Interfaz.LeerBarra(Interfaz.BarraY, controles.Viento.Y, -1, 1, true, .1f)), controles.Foco);
        int nuevaCantidad = (int)Interfaz.LeerBarra(Interfaz.BarraCantidad, cantidad, 1, 20, true);
        if (nuevas != controles || nuevaCantidad != cantidad)
        {
            controles = nuevas;
            if (nuevaCantidad != cantidad)
            {
                cantidad = nuevaCantidad;
                paso = 1;
                reproduciendo = false;
            }
            ActualizarVista();
        }

        if (Interfaz.Pulsado(Interfaz.Reiniciar) || Raylib.IsKeyPressed(KeyboardKey.R))
        {
            reproduciendo = false;
            CambiarPaso(0);
        }
        else if (Interfaz.Pulsado(Interfaz.Atras) || Raylib.IsKeyPressed(KeyboardKey.Left))
        {
            reproduciendo = false;
            CambiarPaso(Math.Max(0, paso - 1));
        }
        else if (Interfaz.Pulsado(Interfaz.Avanzar) || Raylib.IsKeyPressed(KeyboardKey.Enter) || Raylib.IsKeyPressed(KeyboardKey.Right))
        {
            reproduciendo = false;
            CambiarPaso(Math.Min(10, paso + 1));
        }
        else if (Interfaz.Pulsado(Interfaz.Play) || Raylib.IsKeyPressed(KeyboardKey.Space))
        {
            reproduciendo = !reproduciendo;
            if (reproduciendo && paso == 10) CambiarPaso(0);
            reloj = 0;
        }
        else if (reproduciendo && reloj >= 1f)
        {
            CambiarPaso(Math.Min(10, paso + 1));
            if (paso == 10) reproduciendo = false;
        }

        // Una respuesta antigua no debe sobrescribir los controles nuevos.
        if (pendiente != null && pendiente.IsCompleted)
        {
            try
            {
                Respuesta datos = pendiente.GetAwaiter().GetResult();
                if (enviada == new Peticion("bosque", paso, controles, cantidad))
                {
                    if (datos.Filas != 10 || datos.Columnas != 10 || datos.Paso != paso ||
                        datos.Variables != controles || !datos.Resultado.Celdas.SequenceEqual(escena.Resultado.Celdas))
                        throw new InvalidDataException("Actualiza el servidor a la fase 3E.");
                    escena = datos;
                    estado = "API conectada";
                    cambio = false;
                }
            }
            catch (Exception error)
            {
                Console.WriteLine(error.Message);
                estado = "Respaldo local";
                cambio = true;
                reintento = 4f;
            }
            pendiente = null;
        }
        // Esperar a que el usuario suelte la barra evita peticiones por frame.
        if (cambio && pendiente == null && reintento == 0 && espera >= .2f && !Raylib.IsMouseButtonDown(MouseButton.Left))
        {
            enviada = new Peticion("bosque", paso, controles, cantidad);
            pendiente = api.Simular(enviada);
            cambio = false;
            estado = "Consultando API";
        }

        Raylib.BeginDrawing();
        Raylib.ClearBackground(Interfaz.Fondo);
        Interfaz.Dibujar(escena, controles, estado, reproduciendo, cantidad);
        Escena.Dibujar(escena, anterior, transicion, null);
        Raylib.EndDrawing();
    }
}
finally
{
    Tipografia.Liberar();
    Raylib.CloseWindow();
}

void ActualizarVista()
{
    anterior = escena;
    escena = VistaPrueba.Crear(plantilla, paso, cantidad, controles);
    transicion = 0;
    cambio = true;
    espera = 0;
    estado = reintento > 0 ? "Respaldo local" : "Vista local";
}

void CambiarPaso(int nuevo)
{
    if (nuevo != paso)
    {
        paso = nuevo;
        ActualizarVista();
    }
    reloj = 0;
}
