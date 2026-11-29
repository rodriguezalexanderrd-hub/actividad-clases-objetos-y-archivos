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