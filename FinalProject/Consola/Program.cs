using BosqueVivo;
using System.Text.Json;

try
{
    Respuesta datos;

    if (args.Length == 1 && args[0] == "--mock")
    {
        datos = BosqueApi.LeerRespaldo();
        Console.WriteLine("Origen: RESPALDO LOCAL (sin HTTP)");
    }
    else
    {
        using BosqueApi api = new BosqueApi();
        Salud salud = await api.ConsultarSalud();
        Console.WriteLine($"GET health: {salud.Status}");

        Respuesta escenario = await api.ConsultarEscenario();
        Console.WriteLine($"GET escenario: {escenario.Filas} x {escenario.Columnas}, paso {escenario.Paso}");

        string ruta = Path.Combine(AppContext.BaseDirectory, "peticion.json");
        string json = File.ReadAllText(ruta);
        Peticion? peticion = JsonSerializer.Deserialize<Peticion>(json, BosqueApi.Json);
        if (peticion == null)
            throw new InvalidDataException("La petición está vacía.");

        datos = await api.Simular(peticion);
        Console.WriteLine("POST simular: respuesta recibida");
        Console.WriteLine("Origen: API LOCAL (demo)");
    }

    Console.WriteLine($"Paso: {datos.Paso}");
    Console.WriteLine($"Celdas: {datos.Resultado.Celdas.Length}");
    Console.WriteLine($"Riesgo (índice ilustrativo): {datos.Resultado.Riesgo}");

    foreach (Celda celda in datos.Resultado.Celdas)
    {
        Console.WriteLine($"({celda.Fila}, {celda.Columna}) {celda.Estado} - recuperación {celda.Recuperacion}%");
    }
}
catch (Exception error)
{
    Console.WriteLine("ERROR: " + error.Message);
    Console.WriteLine("Revisa el servidor o ejecuta con --mock para leer el respaldo.");
    Environment.ExitCode = 1;
}
