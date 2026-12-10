
using System.Net.Http.Json;
using System.Text.Json;

using HttpClient cliente = new();

while (true)
{
    Console.WriteLine("\n===== PRUEBAS DE API =====");
    Console.WriteLine("1. GET sin credenciales - Pokemon");
    Console.WriteLine("2. GET con token valido - NASA");
    Console.WriteLine("3. GET con token falso - NASA");
    Console.WriteLine("4. POST con API Key - Gemini 3.5 Flash Lite");
    Console.WriteLine("5. Salir");
    Console.Write("\nSelecciona una opcion: ");

    string? opcion = Console.ReadLine();

    try
    {
        switch (opcion)
        {
            case "1":
                await Pokemon();
                break;

            case "2":
                await Nasa("DEMO_KEY");
                break;

            case "3":
                await Nasa("clave_falsa");
                break;

            case "4":
                await Gemini();
                break;

            case "5":
                return;

            default:
                Console.WriteLine("Opcion incorrecta");
                break;
        }
    }
    catch (HttpRequestException ex)
    {
        Console.WriteLine("Error HTTP: " + ex.Message);
    }
    catch (JsonException ex)
    {
        Console.WriteLine("Error JSON: " + ex.Message);
    }
    catch (TaskCanceledException)
    {
        Console.WriteLine("La peticion agoto el tiempo de espera.");
    }

    Console.WriteLine("\nPresiona Enter para continuar.");
    Console.ReadLine();
    Console.Clear();
}


// PRUEBA 1: GET SIN CREDENCIALES

async Task Pokemon()
{
    string url =
        "https://pokeapi.co/api/v2/pokemon/pikachu";

    Console.WriteLine("\nGET sin credenciales - Pokemon");
    Console.WriteLine("URL: " + url);

    using HttpResponseMessage respuesta =
        await cliente.GetAsync(url);

    MostrarEstado(respuesta);

    if (respuesta.IsSuccessStatusCode)
    {
        PokemonDatos? pokemon =
            await respuesta.Content
            .ReadFromJsonAsync<PokemonDatos>();

        if (pokemon != null)
        {
            Console.WriteLine("ID: " + pokemon.Id);
            Console.WriteLine("Nombre: " + pokemon.Name);
            Console.WriteLine("Altura: " + pokemon.Height);
            Console.WriteLine("Peso: " + pokemon.Weight);
        }
    }
    else
    {
        Console.WriteLine(
            await respuesta.Content.ReadAsStringAsync());
    }
}


// PRUEBAS 2 Y 3: GET CON TOKEN

async Task Nasa(string clave)
{
    string url =
        "https://api.nasa.gov/planetary/apod"
        + "?api_key=" + Uri.EscapeDataString(clave)
        + "&date=2024-01-01";

    Console.WriteLine("\nGET con token - NASA");

    using HttpResponseMessage respuesta =
        await cliente.GetAsync(url);

    MostrarEstado(respuesta);

    if (respuesta.IsSuccessStatusCode)
    {
        NasaDatos? datos =
            await respuesta.Content
            .ReadFromJsonAsync<NasaDatos>();

        if (datos != null)
        {
            Console.WriteLine("Fecha: " + datos.Date);
            Console.WriteLine("Titulo: " + datos.Title);
            Console.WriteLine("URL: " + datos.Url);
            Console.WriteLine(
                "Explicacion: " + datos.Explanation);
        }
    }
    else
    {
        Console.WriteLine(
            await respuesta.Content.ReadAsStringAsync());
    }
}


// PRUEBA 4: POST CON API KEY

async Task Gemini()
{
    string url = "https://generativelanguage.googleapis.com/v1beta/models/gemini-3.5-flash-lite:generateContent";

    string? clave =
        Environment.GetEnvironmentVariable("MI_API_KEY");

    if (string.IsNullOrWhiteSpace(clave))
    {
        Console.WriteLine("No se ha configurado la API Key.");
        return;
    }

    using HttpClient clientePost = new();

    clientePost.DefaultRequestHeaders.Add("x-goog-api-key", clave);

    var datos = new
    {
        contents = new[]
        {
            new
            {
                parts = new[]
                {
                    new { text = "Explica en una frase que es un vector." }
                }
            }
        }
    };

    using HttpResponseMessage respuesta =
        await clientePost.PostAsJsonAsync(url, datos);

    MostrarEstado(respuesta);

    if (respuesta.IsSuccessStatusCode)
    {
        JsonElement json =
            await respuesta.Content
            .ReadFromJsonAsync<JsonElement>();

        bool textoEncontrado = false;

        if (json.TryGetProperty("candidates", out JsonElement candidatos)
            && candidatos.ValueKind == JsonValueKind.Array)
        {
            foreach (JsonElement candidato in candidatos.EnumerateArray())
            {
                if (!candidato.TryGetProperty("content", out JsonElement contenido)
                    || !contenido.TryGetProperty("parts", out JsonElement partes)
                    || partes.ValueKind != JsonValueKind.Array)
                {
                    continue;
                }

                foreach (JsonElement parte in partes.EnumerateArray())
                {
                    if (parte.TryGetProperty("text", out JsonElement texto))
                    {
                        Console.WriteLine("Respuesta: " + texto.GetString());
                        textoEncontrado = true;
                    }
                }
            }
        }

        if (!textoEncontrado)
        {
            Console.WriteLine("Gemini no devolvio texto. Respuesta:");
            Console.WriteLine(json);
        }
    }
    else
    {
        Console.WriteLine(
            await respuesta.Content.ReadAsStringAsync());
    }
}


// MOSTRAR CODIGO HTTP

void MostrarEstado(HttpResponseMessage respuesta)
{
    Console.WriteLine(
        $"Estado HTTP: {(int)respuesta.StatusCode} "
        + respuesta.ReasonPhrase);

    Console.WriteLine();
}


// MODELOS DE DATOS

record PokemonDatos(
    int Id,
    string Name,
    int Height,
    int Weight
);

record NasaDatos(
    string Date,
    string Title,
    string Explanation,
    string Url
);
