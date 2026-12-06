namespace Alquileres;

/// <summary>Indica que el recurso ya está alquilado</summary>
internal class RecursoNoDisponibleException : Exception
{
    /// <summary>Crea la excepción con el código del recurso no disponible.</summary>
    public RecursoNoDisponibleException(string codigo) : base($"El recurso {codigo} ya está alquilado.")
    {
        Codigo = codigo;
    }
    /// <summary>Código del recurso que se intentó alquilar.</summary>
    public string Codigo { get; }
} 