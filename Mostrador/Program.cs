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
            Console.WriteLine("==== ALQUILER DE VEHÍCULOS ====");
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
                case "3":
                case "4":
                case "5":
                    // TODO: conectar las operaciones con sus metodos.
                    Console.WriteLine("Opción pendiente de implementar");
                    break;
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
}