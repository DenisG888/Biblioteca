// EJEMPLO DE USO DE CLASES Y OBJETOS
using System;

// POO - CLASE LIBRO

public class Libro
{
    // Atributos privados
    private string nombreLibro;
    private string autor;
    private int añoEdicion;

    // Constructor
    public Libro(string nombreLibro, string autor, int añoEdicion)
    {
        this.nombreLibro = nombreLibro;
        this.autor = autor;
        AñoEdicion = añoEdicion; // Usar la propiedad para validar
    }

    // Propiedades públicas
    public string NombreLibro
    {
        get => nombreLibro;
        set => nombreLibro = value;
    }

    public string Autor
    {
        get => autor;
        set => autor = value;
    }

    public int AñoEdicion
    {
        get => añoEdicion;
        set
        {
            if (value > 1990 && value <= DateTime.Now.Year)
            {
                añoEdicion = value;
            }
            else
            {
                Console.WriteLine("Año de edición inválido.");
            }
        }
    }

    // Método para mostrar información
    public void MostrarInformacion()
    {
        Console.WriteLine($"Nombre del libro: {NombreLibro}, Autor: {Autor}, Año de edición: {AñoEdicion}");
    }
}

// EJEMPLO DE USO DE LA CLASE LIBRO
class Program
{
    public static void Main(string[] args)
    {
        // Crear un objeto de la clase Libro
        Libro miLibro = new Libro("Juan Salvador Gaviota", "Richard Bach", 2018);

        // Mostrar la información del libro
        miLibro.MostrarInformacion();

        // Modificar el año de edición del libro
        miLibro.AñoEdicion = 2021;
        miLibro.MostrarInformacion();

        // Intentar establecer un año no válido
        miLibro.AñoEdicion = 196; // Esto debería mostrar un mensaje de error
    }
}

