using System;
using System.IO;
using System.Text;

// UTF-8 permite leer y mostrar correctamente los acentos y la ñ.
Console.InputEncoding = Encoding.UTF8;
Console.OutputEncoding = Encoding.UTF8;

// El arreglo tiene una posición para cada uno de los cinco libros.
Libros[] libros = new Libros[5];

try
{
    Console.WriteLine("REGISTRO DE LIBROS");

    // Pedimos los datos de cada libro y los guardamos en un objeto.
    for (int i = 0; i < libros.Length; i++)
    {
        // El arreglo empieza en 0, pero mostramos los libros desde el 1.
        Console.WriteLine($"\nLibro {i + 1}");

        libros[i] = new Libros
        {
            Codigo = LeerTexto("Código"),
            Titulo = LeerTexto("Título"),
            Autor = LeerTexto("Autor"),
            Anio = LeerEnteroPositivo("Año"),
            Editorial = LeerTexto("Editorial"),
            NumeroPaginas = LeerEnteroPositivo("Número de páginas")
        };
    }
}


// Reunimos los datos en un solo texto para mostrarlo y guardarlo.
    StringBuilder datos = new StringBuilder();

    for (int i = 0; i < libros.Length; i++)
    {
        Libros libro = libros[i];

        datos.AppendLine($"Libro {i + 1}");
        datos.AppendLine($"Código: {libro.Codigo}");
        datos.AppendLine($"Título: {libro.Titulo}");
        datos.AppendLine($"Autor: {libro.Autor}");
        datos.AppendLine($"Año: {libro.Anio}");
        datos.AppendLine($"Editorial: {libro.Editorial}");
        datos.AppendLine($"Número de páginas: {libro.NumeroPaginas}");
        datos.AppendLine();
    }

    string contenido = datos.ToString();

    Console.WriteLine("\nLIBROS REGISTRADOS\n");
    Console.Write(contenido);

    // Guardamos el archivo junto al ejecutable y mostramos su ruta.
    string ruta = Path.Combine(AppContext.BaseDirectory, "Libros.txt");
    File.WriteAllText(ruta, contenido, Encoding.UTF8);

    Console.WriteLine($"Archivo guardado en: {ruta}");
    return 0;
}
// Mostramos un mensaje si se interrumpe la entrada o falla el guardado.
catch (EndOfStreamException)
{
    Console.Error.WriteLine("La entrada terminó antes de registrar los cinco libros.");
    return 1;
}
catch (IOException error)
{
    Console.Error.WriteLine($"Error de entrada o salida: {error.Message}");
    return 1;
}
catch (UnauthorizedAccessException error)
{
    Console.Error.WriteLine($"No se pudo guardar el archivo: {error.Message}");
    return 1;
}

// Pide un dato de texto hasta que el usuario escriba algo.
static string LeerTexto(string campo)
{
    while (true)
    {
        Console.Write($"{campo}: ");
        string texto = Console.ReadLine() ?? throw new EndOfStreamException();

        if (!string.IsNullOrWhiteSpace(texto))
        {
            return texto.Trim();
        }

        Console.WriteLine("Este campo es obligatorio.");
    }
}

// Valida que el año y el número de páginas sean enteros mayores que cero.
static int LeerEnteroPositivo(string campo)
{
    while (true)
    {
        string texto = LeerTexto(campo);

        if (int.TryParse(texto, out int numero) && numero > 0)
        {
            return numero;
        }

        Console.WriteLine("Escribe un número entero mayor que cero.");
    }
}

// Cada objeto de esta clase representa un libro con sus seis datos.
public class Libros
{
    public string Codigo { get; set; } = "";
    public string Titulo { get; set; } = "";
    public string Autor { get; set; } = "";
    public int Anio { get; set; }
    public string Editorial { get; set; } = "";
    public int NumeroPaginas { get; set; }
}
