namespace Alquileres;

/// <summary>Representa un recurso que se puede alquilar</summary>>
public class Recurso
{
    /// <summary>Todos los vehiculos comparten este contador</summary>
    private static int _siguienteNumero = 1;

    /// <summary>
    /// Crea un recurso con su código, nombre y precio por día
    /// </summary>
    /// <param name="prefijo"></param>
    /// <param name="nombre"></param>
    /// <param name="precioDia"></param>
    /// <exception cref="ArgumentException"></exception>
    /// <exception cref="ArgumentOutOfRangeException"></exception>
    public Recurso(string prefijo, string nombre, decimal precioDia)
    {
        if (string.IsNullOrWhiteSpace(nombre))
        {
            throw new ArgumentException("El nombre es obligatorio. ", nameof(nombre));
        }

        if (precioDia <= 0m)
        {
            throw new ArgumentOutOfRangeException(nameof(precioDia), "El precio por día debe ser mayor de cero. ");
        }

        Nombre = nombre;
        PrecioDia = precioDia;
        Codigo = $"{prefijo}-{_siguienteNumero:D3}";
        _siguienteNumero++;
    }
    
    /// <summary>Código que identifica el recurso</summary>
    public string Codigo { get; }
    
    /// <summary>Nombre del recurso</summary>
    public string Nombre { get; }
    
    /// <summary>Precio del recurso por dia</summary>
    public decimal PrecioDia { get; }
    
    /// <summary>Indica si el recurso se puede alquilar</summary>
    public bool Disponible { get; private set; } = true;

    /// <summary>Número de veces que se ha alquilado el recurso</summary>
    public int VecesAlquilado { get; private set; } 
    
    /// <summary>Número total de recursos creados por el constructor base</summary>
    public static int TotalCreados => _siguienteNumero - 1;

    /// <summary>
    /// Calcula el importe del alquiler para los días indicados
    /// </summary>
    /// <param name="dias"></param>
    /// <returns>Devuelve el precio multiplicado por días</returns>
    /// <exception cref="ArgumentOutOfRangeException"></exception>
    public virtual decimal Precio(int dias)
    {
        if (dias < 1)
        {
            throw new ArgumentOutOfRangeException(
                nameof(dias), "El alquiler debe durar al menos un día. ");
        }

        return PrecioDia * dias;
    }
    
    /// <summary>Devuelve los datos comunes del recurso para el catálogo</summary>
    public override string ToString()
    {
        string estado = Disponible ? "Disponible" : "Alquilado";
        return $"{Codigo} · {Nombre} · {PrecioDia:C}/día · {estado}";
    }
    
    /// <summary>Alquila el recurso y devuelve el importe del alquiler.</summary>
    public decimal Alquilar(int dias)
    {
        if (!Disponible)
        {
            throw new RecursoNoDisponibleException(Codigo);
        }

        decimal importe = Precio(dias);

        Disponible = false;
        VecesAlquilado++;

        return importe;
    }
    
    /// <summary>Vuelve a dejar disponible el recurso alquilado</summary>
    public void Devolver()
    {
        if (Disponible)
        {
            throw new InvalidOperationException($"El recurso {Codigo} no está alquilado.");
        }

        Disponible = true;
    }
    
    /// <summary>Comprueba si el código coincide sin distinguir mayúsculas.</summary>
    internal bool CoincideCodigo(string? codigo)
    {
        return string.Equals(Codigo, codigo, StringComparison.OrdinalIgnoreCase);
    }
}
