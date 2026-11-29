# Actividad de clases, objetos y archivos

Práctica de Algoritmos Computacionales. El programa en C# captura cinco libros por teclado, muestra sus datos en pantalla y los guarda en `Libros.txt`. El código está en `Program.cs` y las capturas se agregan en `fotos/`.
Actividad de clases, objetos y archivos

Asignatura: Algoritmos Computacionales  
Profesor: Gamalier Reyes del Carmen  
Lenguaje: C#  
Tipo de aplicación: Consola

Integrantes

Nombre | Matrícula 

Jhesmi Malvelis Alcántara  26-2-EISN-021 
Alexander Rodriguez  26-EISN-2-010 
Genny Yunior Sánchez Tavarez  26-EISN-2-030 
Jonathan Sanchez | 26-EISN-2-041 
Oreily Esther Daniel Ramos  26-EISN-2-029 

Descripción

Hicimos un programa en C# que registra cinco libros. Los datos se ingresan por teclado y al final se muestran en pantalla y se guardan en un archivo de texto.

Datos de entrada

Por cada libro se pide el código, el título, el autor, el año de publicación, la editorial y el número de páginas. Si un campo está vacío, el programa vuelve a pedirlo. El año y la cantidad de páginas deben ser números enteros mayores que cero.

Procesamiento de los datos

Cada libro se guarda como un objeto de la clase Libros dentro de un arreglo de cinco posiciones. Cuando se completa la captura, el programa recorre el arreglo para mostrar y guardar la información.

Datos de salida

La consola muestra los registros con los encabezados Libro 1 a Libro 5. Los mismos datos se guardan en Libros.txt. Al final, el programa muestra la ruta completa del archivo.

Organización del código

Program.cs contiene la clase Libros y el código que recibe, valida, muestra y guarda los datos. RegistroLibros.csproj permite compilar y ejecutar el programa con .NET 10.

Cómo ejecutar

Con el SDK de .NET 10 instalado, descarga y descomprime el repositorio. Abre en Visual Studio Code la carpeta que contiene Program.cs y RegistroLibros.csproj. En la terminal integrada, ejecuta:

bash
dotnet run


Introduce los datos de los cinco libros. Al terminar, revisa los resultados en la consola y abre Libros.txt desde la ruta que muestra el programa.

Ejemplo de prueba

Para el primer registro puedes usar el código L001, el título El principito, el autor Antoine de Saint-Exupéry, el año 1943, la editorial Reynal & Hitchcock y 96 páginas. Completa los otros cuatro registros y comprueba que los cinco aparezcan en pantalla y en Libros.txt.

Capturas del programa en ejecución

Ingreso de los datos por teclado

![Ingreso de los datos de los libros](fotos/01-ingreso-de-datos.png)

Datos de los cinco libros en pantalla

![Resultados del programa en la consola](fotos/02-resultados-en-pantalla.png)

Archivo de texto con los datos guardados

![Contenido de Libros.txt](fotos/03-archivo-libros.png)

Ruta donde se guardó el archivo

![Ruta de Libros.txt](fotos/04-ruta-del-archivo.png)
