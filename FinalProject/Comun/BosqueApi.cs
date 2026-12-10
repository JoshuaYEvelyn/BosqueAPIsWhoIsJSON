using System.Net.Http.Json;
using System.Text.Json;

namespace BosqueVivo;

// Estos modelos tienen las mismas propiedades que nuestro contrato JSON.
public record Viento(float X, float Y);
public record Foco(int Fila, int Columna);
public record Variables(float Sequedad, float Temperatura, float Vegetacion,
    Viento Viento, Foco Foco);
public record Peticion(string Escenario, int Paso, Variables Variables, int? CantidadMuestras = null);
public record Celda(int Fila, int Columna, string Estado, float Recuperacion);
public record Resultado(float Riesgo, Celda[] Celdas);
public record Visual(float Intensidad, Viento Direccion);
public record Respuesta(string Estado, string Modo, string Escenario, int Paso,
    int Filas, int Columnas, Variables Variables, Resultado Resultado, Visual Visual);
public record Salud(string Status, string Servicio, string Modo);

public class BosqueApi : IDisposable
{
    private readonly HttpClient cliente = new HttpClient
    {
        BaseAddress = new Uri("http://127.0.0.1:3000/"),
        Timeout = TimeSpan.FromSeconds(6)
    };

    public static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

    // GET: comprobar que el servidor responde.
    public async Task<Salud> ConsultarSalud()
    {
        Salud? salud = await cliente.GetFromJsonAsync<Salud>("api/health");
        if (salud == null || salud.Status != "ok")
            throw new InvalidDataException("El servidor no confirmó su estado.");
        return salud;
    }

    // GET: obtener el cuadro inicial.
    public async Task<Respuesta> ConsultarEscenario()
    {
        Respuesta? datos = await cliente.GetFromJsonAsync<Respuesta>("api/escenario");
        return Validar(datos);
    }

    // POST: enviar los datos y leer la respuesta.
    public async Task<Respuesta> Simular(Peticion peticion)
    {
        using HttpResponseMessage respuesta = await cliente.PostAsJsonAsync("api/simular", peticion);
        if (!respuesta.IsSuccessStatusCode)
        {
            string detalle = await respuesta.Content.ReadAsStringAsync();
            throw new HttpRequestException($"HTTP {(int)respuesta.StatusCode}: {detalle}");
        }
        Respuesta? datos = await respuesta.Content.ReadFromJsonAsync<Respuesta>();
        return Validar(datos);
    }

    // Leer un cuadro guardado, sin hacer peticiones HTTP.
    public static Respuesta LeerRespaldo()
    {
        string ruta = Path.Combine(AppContext.BaseDirectory, "mock-response.json");
        string contenido = File.ReadAllText(ruta);
        return Validar(JsonSerializer.Deserialize<Respuesta>(contenido, Json));
    }

    private static Respuesta Validar(Respuesta? datos)
    {
        if (datos == null || datos.Estado != "ok" || datos.Escenario != "bosque" ||
            datos.Variables == null || datos.Resultado == null || datos.Visual == null ||
            datos.Visual.Direccion == null || datos.Resultado.Celdas == null ||
            datos.Filas <= 0 || datos.Columnas <= 0 ||
            datos.Resultado.Celdas.Length != (long)datos.Filas * datos.Columnas)
            throw new InvalidDataException("La respuesta no cumple el contrato del bosque.");

        return datos;
    }

    public void Dispose()
    {
        cliente.Dispose();
    }
}
