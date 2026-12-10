using BosqueVivo;
using Raylib_cs;
using System.Text.Json;

using BosqueApi api = new BosqueApi();
Respuesta? escena = null;
Respuesta? anterior = null;
Variables? controles = null;
Task<Respuesta>? pendiente = null;
Respuesta[] respaldo = Array.Empty<Respuesta>();
bool local = false;
bool reproduciendo = false;
float transicion = 1f;
float reloj = 0f;
string estado = "Inicio";
string origen = "Sin datos";
string aviso = "Conectando...";

// Un respaldo es una coleccion de cuadros guardados, no otro servidor.
try
{
    string ruta = Path.Combine(AppContext.BaseDirectory, "mock-pasos.json");
    respaldo = JsonSerializer.Deserialize<Respuesta[]>(File.ReadAllText(ruta), BosqueApi.Json)
        ?? Array.Empty<Respuesta>();
    if (respaldo.Length != 11 || respaldo.Any(c => c.Filas != 10 || c.Columnas != 10 ||
        c.Resultado.Celdas.Length != 100))
        respaldo = Array.Empty<Respuesta>();
}
catch (Exception)
{
    respaldo = Array.Empty<Respuesta>();
}

Raylib.InitWindow(1200, 820, "Bosque Vivo | Sistemas Vivos");
Raylib.SetTargetFPS(60);
Conectar();
try
{
    while (!Raylib.WindowShouldClose())
    {
        float dt = Raylib.GetFrameTime();
        transicion = Math.Min(1, transicion + dt / .35f);
        reloj += dt;

        // Una tarea HTTP pendiente no impide que Raylib dibuje.
        if (pendiente != null && pendiente.IsCompleted)
        {
            try
            {
                Respuesta datos = pendiente.GetAwaiter().GetResult();
                if (datos.Filas != 10 || datos.Columnas != 10 || datos.Paso < 0 || datos.Paso > 10)
                    throw new InvalidDataException("Cuadro incompatible con fase 3A.");
                AplicarCuadro(datos, false);
            }
            catch (Exception error)
            {
                estado = "Error";
                aviso = "Fallo de API. Usa respaldo.";
                Console.WriteLine(error.Message);
                reproduciendo = false;
                // Conservamos la ultima respuesta y su origen real.
            }
            pendiente = null;
        }

        // Se puede pausar incluso durante una peticion.
        if (reproduciendo && (Interfaz.Pulsado(Interfaz.Play) || Raylib.IsKeyPressed(KeyboardKey.Space)))
        {
            reproduciendo = false;
        }
        else if (pendiente == null)
        {
            if (Interfaz.Pulsado(Interfaz.Api) || Raylib.IsKeyPressed(KeyboardKey.A))
                Conectar();
            else if (Interfaz.Pulsado(Interfaz.Mock) || Raylib.IsKeyPressed(KeyboardKey.M))
            {
                reproduciendo = false;
                if (respaldo.Length > 0) AplicarCuadro(respaldo[0], true);
                else aviso = "No se encontro el respaldo.";
            }
            else if (escena != null && controles != null)
            {
                if (!local && !reproduciendo)
                {
                    // Las barras editan un borrador. El POST ocurre al aplicar o avanzar.
                    float seca = Interfaz.LeerBarra(Interfaz.BarraSeca, controles.Sequedad, 0, 100, true);
                    float temp = Interfaz.LeerBarra(Interfaz.BarraTemp, controles.Temperatura, -10, 50, true);
                    float veg = Interfaz.LeerBarra(Interfaz.BarraVeg, controles.Vegetacion, 0, 100, true);
                    float vx = Interfaz.LeerBarra(Interfaz.BarraX, controles.Viento.X, -1, 1, true, .1f);
                    float vy = Interfaz.LeerBarra(Interfaz.BarraY, controles.Viento.Y, -1, 1, true, .1f);
                    Foco foco = controles.Foco;
                    if (Raylib.IsMouseButtonPressed(MouseButton.Left))
                        foco = Escena.CeldaSeleccionada(escena) ?? foco;
                    controles = new Variables(seca, temp, veg, new Viento(vx, vy), foco);
                }

                if (Interfaz.Pulsado(Interfaz.Reiniciar) || Raylib.IsKeyPressed(KeyboardKey.R))
                {
                    reproduciendo = false;
                    PedirPaso(0);
                }
                else if (Interfaz.Pulsado(Interfaz.Atras) || Raylib.IsKeyPressed(KeyboardKey.Left))
                {
                    reproduciendo = false;
                    if (escena.Paso > 0) PedirPaso(escena.Paso - 1);
                }
                else if (Interfaz.Pulsado(Interfaz.Avanzar) || Raylib.IsKeyPressed(KeyboardKey.Enter) || Raylib.IsKeyPressed(KeyboardKey.Right))
                {
                    reproduciendo = false;
                    if (escena.Paso < 10) PedirPaso(escena.Paso + 1);
                }
                else if (!local && !reproduciendo && Interfaz.Pulsado(Interfaz.Aplicar))
                    PedirPaso(escena.Paso);
                else if (Interfaz.Pulsado(Interfaz.Play) || Raylib.IsKeyPressed(KeyboardKey.Space))
                {
                    if (escena.Paso < 10)
                    {
                        reproduciendo = true;
                        reloj = 0;
                    }
                }
                else if (reproduciendo && reloj >= 1f)
                {
                    if (escena.Paso < 10) PedirPaso(escena.Paso + 1);
                    else reproduciendo = false;
                }
            }
        }

        Raylib.BeginDrawing();
        Raylib.ClearBackground(Interfaz.Fondo);
        Interfaz.Dibujar(escena, controles, estado, origen, aviso, pendiente != null, local, reproduciendo, respaldo.Length > 0);
        Escena.Dibujar(escena, anterior, transicion, controles?.Foco);
        Raylib.EndDrawing();
    }
}
finally
{
    Raylib.CloseWindow();
}

void Conectar()
{
    reproduciendo = false;
    estado = "Cargando";
    aviso = "Consultando API...";
    pendiente = api.ConsultarEscenario();
}

void AplicarCuadro(Respuesta datos, bool esLocal)
{
    anterior = escena;
    escena = datos;
    controles = datos.Variables;
    transicion = anterior == null ? 1f : 0f;
    reloj = 0;
    local = esLocal;
    origen = esLocal ? "JSON local" : "Puerto 3000";
    estado = esLocal ? "Respaldo" : "API";
    aviso = esLocal ? "Cuadro guardado." : "HTTP correcto.";
    if (datos.Paso == 10) reproduciendo = false;
}

void PedirPaso(int paso)
{
    if (controles == null) return;
    reloj = 0;
    if (local)
    {
        AplicarCuadro(respaldo[paso], true);
    }
    else
    {
        Peticion peticion = new Peticion("bosque", paso, controles);
        pendiente = api.Simular(peticion);
        estado = "Cargando";
        aviso = "Esperando respuesta...";
    }
}
