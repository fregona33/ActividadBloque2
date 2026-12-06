namespace Alquileres;

/// <summary>
/// Representa una moto en alquiler
/// </summary>
public class Moto : Recurso
{
    private const string Prefijo = "MOT";
    private const decimal TarifaDiaria = 25m;

    /// <summary>
    /// Crea una moto con el nombre y la cilindrada indicados
    /// </summary>
    /// <param name="nombre"></param>
    /// <param name="cilindrada"></param>
    /// <exception cref="ArgumentOutOfRangeException"></exception>
    public Moto(string nombre, int cilindrada) : base(Prefijo, nombre, TarifaDiaria)
    {

        if (cilindrada < 50)
        {
            throw new ArgumentOutOfRangeException(
                nameof(cilindrada), "La cilindrada debe ser de al menos 50 cc. ");
        }

        Cilindrada = cilindrada;
    }
    /// <summary>
    ///  Cilindrada de la moto en centímetros cúbicos.
    /// </summary>
    public int Cilindrada { get; }

    /// <summary>Calcula el precio con un 10 % de descuento desde 7 días</summary>
    public override decimal Precio(int dias)
    {
        decimal total = base.Precio(dias);
        
        if (dias >= 7)
        {
            total *= 0.90m;
        }

        return Math.Round(total, 2);
    }
    public override string ToString()
    {
        return $"{base.ToString()} · {Cilindrada} cc.";
    }
}