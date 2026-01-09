using System;

public class Persona
{
    public string Nombre { get; set; }
    public int Edad { get; set; }

    public Persona(string nombre, int edad)
    {
        Nombre = nombre;
        Edad = edad;
    }

    public void Imprimir()
    {
        Console.WriteLine($"Nombre: {Nombre}, Edad: {Edad}");
    }
}

public class Empleado : Persona
{
    public double Sueldo { get; set; }

    public Empleado(string nombre, int edad, double sueldo) : base(nombre, edad)
    {
        Sueldo = sueldo;
    }

    public void ImprimirSueldo()
    {
        Console.WriteLine($"Sueldo: ${Sueldo:N2}");
    }
}

class Program
{
    static void Main()
    {
        // Crear y usar un objeto de la clase Persona
        Persona persona1 = new Persona("Ana", 30);
        Console.WriteLine("=== Persona ===");
        persona1.Imprimir();
        Console.WriteLine($"Acceso directo a nombre: {persona1.Nombre}");
        Console.WriteLine($"Acceso directo a edad: {persona1.Edad}");

        // Modificar propiedades
        persona1.Edad = 31;
        persona1.Nombre = "Ana López";
        persona1.Imprimir();

        Console.WriteLine("\n=== Empleado ===");
        // Crear y usar un objeto de la clase Empleado
        Empleado empleado1 = new Empleado("Carlos", 25, 45000);
        empleado1.Imprimir();          // Método heredado
        empleado1.ImprimirSueldo();    // Método propio

        Console.WriteLine($"Nombre del empleado: {empleado1.Nombre}");
        Console.WriteLine($"Edad del empleado: {empleado1.Edad}");
        Console.WriteLine($"Sueldo del empleado: ${empleado1.Sueldo:N2}");

        // Modificar sueldo
        empleado1.Sueldo = 48000;
        empleado1.ImprimirSueldo();
    }
}