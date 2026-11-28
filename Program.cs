using System.Text;
using System;
using System.IO;

Console.InputEncoding = Encoding.UTF8;
Console.OutputEncoding = Encoding.UTF8;
Libros[] libros = new Libros[5];

try
{
    Console.WriteLine("REGISTRO DE LIBROS");
    for (int i = 0; i < libros.Length; i++)
    {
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

    string ruta = Path.Combine(AppContext.BaseDirectory, "Libros.txt");
    File.WriteAllText(ruta, contenido, Encoding.UTF8);
    Console.WriteLine($"Archivo guardado en: {ruta}");
    return 0;
}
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

public class Libros
{
    public string Codigo { get; set; } = "";
    public string Titulo { get; set; } = "";
    public string Autor { get; set; } = "";
    public int Anio { get; set; }
    public string Editorial { get; set; } = "";
    public int NumeroPaginas { get; set; }
}
