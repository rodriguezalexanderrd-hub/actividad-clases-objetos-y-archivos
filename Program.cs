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
