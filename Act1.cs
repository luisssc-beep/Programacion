using System;

public class Producto
{
    // Atributos privados
    private string codigo;
    private string descripcion;
    private double precio;

    // Constructor (opcional, pero recomendado para inicializar)
    public Producto(string codigo, string descripcion, double precio)
    {
        this.codigo = codigo;
        this.descripcion = descripcion;
        this.precio = precio;
    }

    // Constructor por defecto (opcional)
    public Producto() { }

    // Propiedades públicas (Getters y Setters)
    public string Codigo
    {
        get { return codigo; }
        set { codigo = value; }
    }

    public string Descripcion
    {
        get { return descripcion; }
        set { descripcion = value; }
    }

    public double Precio
    {
        get { return precio; }
        set { precio = value; }
    }

    // Ejemplo de método de uso
    public void MostrarInformacion()
    {
        Console.WriteLine($"Código: {Codigo}");
        Console.WriteLine($"Descripción: {Descripcion}");
        Console.WriteLine($"Precio: {Precio:C}"); // :C formatea como moneda
    }
}

class Program
{
    static void Main()
    {
        // Crear un producto usando el constructor con parámetros
        Producto producto1 = new Producto("P001", "Laptop Gamer", 1200.50);
        Console.WriteLine("=== Producto 1 ===");
        producto1.MostrarInformacion();

        // Crear un producto con el constructor por defecto y asignar valores después
        Producto producto2 = new Producto();
        producto2.Codigo = "P002";
        producto2.Descripcion = "Mouse Óptico";
        producto2.Precio = 25.99;

        Console.WriteLine("\n=== Producto 2 ===");
        producto2.MostrarInformacion();

        // Modificar un valor y volver a mostrar
        producto2.Precio = 29.99;
        Console.WriteLine("\n=== Producto 2 (actualizado) ===");
        producto2.MostrarInformacion();
    }
}