namespace Alquileres;

/// <summary>
/// Representa un coche en alquiler
/// </summary>
public class Coche : Recurso
{
    private const string Prefijo = "COC";
    private const decimal TarifaDiaria = 40m;

    /// <summary>
    /// Crea un coche con el nombre y las plazas indicados.
    /// </summary>
    /// <param name="nombre"></param>
    /// <param name="plazas"></param>
    /// <exception cref="ArgumentOutOfRangeException"></exception>
    public Coche(string nombre, int plazas) : base(Prefijo, nombre, TarifaDiaria)
    {
        if (plazas < 2 || plazas > 9)
        {
            throw new ArgumentOutOfRangeException(
                nameof(plazas), "El coche debe tener entre 2 y 9 plazas. ");
        }

        Plazas = plazas;
    }
    
    public int Plazas { get; }

    public override string ToString()
    {
        return $"{base.ToString()} · {Plazas} plazas.";
    }
}
