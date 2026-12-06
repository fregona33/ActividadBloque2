namespace Alquileres;

/// <summary>
/// Gestiona los recursos del servicio de alquiler
/// </summary>
public class Catalogo
{
    private readonly List<Recurso> _recursos = new List<Recurso>();
    
    public decimal Recaudado { get; private set; }

    public void Añadir(Recurso recurso)
    {
        _recursos.Add(recurso);
    }

    public bool IntentaBuscar(string? codigo, out Recurso? recurso)
    {
        foreach (Recurso actual in _recursos)
        {
            if (string.Equals(actual.Codigo, codigo, StringComparison.OrdinalIgnoreCase))
            {
                recurso = actual;
                return true;
            }
        }

        recurso = null;
        return false;
    }
    
    /// <summary>
    /// Alquila un recurso y suma el importe a la recaudación.
    /// </summary>
    public decimal Alquilar(Recurso recurso, int dias)
    {
        decimal importe = recurso.Alquilar(dias);
        Recaudado += importe;
        return importe;
    }

    /// <summary>
    /// Devuelve el número de recursos de disponibles y alquilados.
    /// </summary>
    public (int disponibles, int alquilados) Estado()
    {
        int disponibles = 0;

        foreach (Recurso recurso in _recursos)
        {
            if (recurso.Disponible)
            {
                disponibles++;
            }
        }

        return (disponibles, _recursos.Count - disponibles);
    }

    /// <summary>
    /// Devuelve una copia de la lista de recursos
    /// </summary>
    public List<Recurso> Todos()
    {
        return new List<Recurso>(_recursos);
    }
}