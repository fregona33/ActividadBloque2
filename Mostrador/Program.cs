using System.Globalization;
using System.Text;
using Alquileres;

namespace ActividadBloque2;

class Program
{
    static void Main(string[] args)
    {
        CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("es-ES");
        Console.OutputEncoding = Encoding.UTF8;

        Catalogo catalogo = CrearCatalogoInicial();

        while (true)
        {
            Console.WriteLine("==== CONCESIONARIO DE VEHÍCULOS ====");
            Console.WriteLine("\n1. Catálogo");
            Console.WriteLine("2. Alta");
            Console.WriteLine("3. Alquilar");
            Console.WriteLine("4. Devolver");
            Console.WriteLine("5. Resumen");
            Console.WriteLine("0. Salir");
            Console.Write("Opción: ");

            string? opcion = Console.ReadLine();

            if (opcion == null)
                return;

            switch (opcion.Trim())
            {
                case "1":
                    MostrarCatalogo(catalogo);
                    break;
                case "2":
                    if (!DarDeAlta(catalogo))
                        return;
                    
                    break;
                case "3":
                    if (!AlquilarVehiculo(catalogo))
                        return;
                    break;
                case "4":
                    if (!DevolverVehiculo(catalogo))
                        return;
                    break;
                case "5":
                    MostrarResumen(catalogo);
                    break;
                    // TODO: conectar las operaciones con sus metodos.
                
                case "0":
                    Console.WriteLine("Hasta pronto!");
                    return;
                
                default:
                    Console.WriteLine("Opción desconocida. ");
                    break;
            }
        }
        MostrarCatalogo(catalogo);
    }

    private static Catalogo CrearCatalogoInicial()
    {
        Catalogo catalogo = new Catalogo();
        
        catalogo.Añadir(new Coche("Seat Ibiza", 5));
        catalogo.Añadir(new Moto("HondaPCX", 125));
        catalogo.Añadir(new Coche("Seat Ibiza", 5));

        return catalogo;
    }

    private static void MostrarCatalogo(Catalogo catalogo)
    {
        foreach (Recurso recurso in catalogo.Todos())
        {
            Console.WriteLine(recurso);
        }
    }

    private static bool DarDeAlta(Catalogo catalogo)
    {
        Console.Write("Tipo (C = coche, M = moto): ");
        string? tipo = Console.ReadLine();

        if (tipo is null)
            return false;

        tipo = tipo.Trim().ToUpperInvariant();

        if (tipo != "C" && tipo != "M")
        {
            Console.WriteLine("Tipo desconocido. ");
            return true;
        }
        
        Console.Write("Nombre: ");
        string? nombre = Console.ReadLine();

        if (nombre == null)
            return false;
        
        Console.Write(tipo == "C" ? "Plazas (2 a 9): " : "Cilindrada >= 50 cc: ");
        string? entrada = Console.ReadLine();

        if (entrada == null)
            return false;

        if (!int.TryParse(entrada, out int dato))
        {
            Console.WriteLine("Introduce un número entero. ");
            return true;
        }
        
        try
        {
            Recurso recurso = tipo == "C"
                ? new Coche(nombre.Trim(), dato)
                : new Moto(nombre.Trim(), dato);

            catalogo.Añadir(recurso);
            Console.WriteLine($"Dado de alta: {recurso.Codigo}");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine(ex.Message);
        }
        return true;
    }

    private static bool AlquilarVehiculo(Catalogo catalogo)
    {
        Console.Write("Codigo: ");
        string? codigo = Console.ReadLine();

        if (codigo == null)
            return false;

        if (!catalogo.IntentaBuscar(codigo.Trim(), out Recurso? recurso) || recurso == null)
        {
            Console.WriteLine("No se encontró ningún vehículo con ese código");
            return true;
        }
        
        Console.Write("Dias: ");
        string? entrada = Console.ReadLine();

        if (entrada == null)
            return false;

        if (!int.TryParse(entrada, out int dias))
        {
            Console.WriteLine("Introduce un número entero de días");
            return true;
        }
        
        try
        {
            decimal importe = catalogo.Alquilar(recurso, dias);
            Console.WriteLine($"Alquilado {recurso.Codigo}. Importe: {importe:C}");
        }
        catch (RecursoNoDisponibleException ex)
        {
            Console.WriteLine($"No se puede alquilar: {ex.Message}");
        }
        catch (ArgumentOutOfRangeException ex)
        {
            Console.WriteLine(ex.Message);
        }

        return true;
    }
    
    private static bool DevolverVehiculo(Catalogo catalogo)
    {
        Console.Write("Código: ");
        string? codigo = Console.ReadLine();

        if (codigo is null)
        {
            return false;
        }

        if (!catalogo.IntentaBuscar(codigo.Trim(), out Recurso? recurso) || recurso is null)
        {
            Console.WriteLine("No se encontró ningún vehículo con ese código.");
            return true;
        }

        try
        {
            recurso.Devolver();
            Console.WriteLine($"Devuelto {recurso.Codigo}.");
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine(ex.Message);
        }

        return true;
    }

    private static void MostrarResumen(Catalogo catalogo)
    {
        (int disponibles, int alquilados) = catalogo.Estado();

        int coches = 0;
        int motos = 0;


        foreach (Recurso recurso in catalogo.Todos())
        {
            if (recurso is Coche)
                coches++;

            if (recurso is Moto)
                motos++;
        }
        
        Console.WriteLine($"Total de vehículos: {disponibles + alquilados}");
        Console.WriteLine($"Disponibles: {disponibles} · Alquilados: {alquilados}");
        Console.WriteLine($"Coches: {coches} · Motos: {motos}");
        Console.WriteLine($"Recaudado: {catalogo.Recaudado}");
    }
}