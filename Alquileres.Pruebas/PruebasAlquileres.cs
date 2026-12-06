using Alquileres;
using Xunit;
using Assert = Xunit.Assert;

namespace Alquileres.Pruebas;


public class PruebasAlquileres
{
    
    /// <summary>
    /// Comprueba el precio del coche desde el mínimo de un día.
    /// </summary>
    /// <param name="dias"></param>
    /// <param name="esperado"></param>
    [Xunit.Theory]
    [InlineData(1, 40)]
    [InlineData(3, 120)]
    public void PrecioCoche_MultiplicaTarifaPorDias(int dias, int esperado)
    {
        Coche coche = new Coche("Seat Ibiza", 5);

        decimal precio = coche.Precio(dias);

        Assert.Equal(esperado, precio);
    }

    /// <summary>
    /// Comprueba la tarifa de la moto antes y después del descuento
    /// </summary>
    /// <param name="dias"></param>
    /// <param name="centimosEsperados"></param>
    [Xunit.Theory]
    [InlineData(1, 2500)]
    [InlineData(6, 15000)]
    [InlineData(7, 15750)]
    [InlineData(8, 18000)]
    public void PrecioMoto_AplicaElDescuentoDesdeSieteDias(int dias, int centimosEsperados)
    {
        Moto moto = new Moto("Honda PCX", 125);

        // Se usan céntimos enteros en InlineData y se convierten a euros.
        Assert.Equal(centimosEsperados / 100m, moto.Precio(dias));
    }
    
    /// <summary>
    /// Comprueba en un límite que el precio es correcto y no se aplica el descuento
    /// </summary>
    [Fact]
    public void PrecioMoto_ConSeisDias_Cuesta150Euros()
    {
        Moto moto = new Moto("Honda PCX", 125);

        decimal precio = moto.Precio(6);

        Assert.Equal(150m, precio);
    }
    
    /// <summary>Comprueba que se aceptan los límites de plazas.</summary>
    [Xunit.Theory]
    [InlineData(2)]
    [InlineData(9)]
    public void ConstructorCoche_AceptaLasPlazasLimite(int plazas)
    {
        Coche coche = new Coche("Coche de prueba", plazas);

        Assert.Equal(plazas, coche.Plazas);
    }
    
    /// <summary>Comprueba que se rechazan las plazas fuera del rango.</summary>
    [Xunit.Theory]
    [InlineData(1)]
    [InlineData(10)]
    public void ConstructorCoche_RechazaLasPlazasInvalidas(int plazas)
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => new Coche("Coche de prueba", plazas));
    }
    
    /// <summary>Comprueba que se acepta la cilindrada mínima.</summary>
    [Fact]
    public void ConstructorMoto_AceptaCincuentaCc()
    {
        Moto moto = new Moto("Moto de prueba", 50);

        Assert.Equal(50, moto.Cilindrada);
    }
    
    /// <summary>Comprueba que se rechaza una cilindrada inferior al mínimo.</summary>
    [Fact]
    public void ConstructorMoto_RechazaCuarentaYNueveCc()
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => new Moto("Moto de prueba", 49));
    }
    
    /// <summary>Comprueba que el nombre del recurso es obligatorio.</summary>
    [Xunit.Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void ConstructorRecurso_RechazaElNombreVacio(string nombre)
    {
        Assert.Throws<ArgumentException>(() => new Recurso("COC", nombre, 40m));
    }

    /// <summary>Comprueba que el precio diario debe ser positivo.</summary>
    [Xunit.Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void ConstructorRecurso_RechazaElPrecioNoPositivo(int precioDia)
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => new Recurso("COC", "Seat Ibiza", precioDia));
    }

    /// <summary>Comprueba los códigos y el contador compartido entre tipos.</summary>
    [Fact]
    public void Codigos_UsanUnContadorCompartido()
    {
        int totalAntes = Recurso.TotalCreados;

        Coche coche = new Coche("Seat Ibiza", 5);
        Moto moto = new Moto("Honda PCX", 125);

        Assert.Equal($"COC-{totalAntes + 1:D3}", coche.Codigo);
        Assert.Equal($"MOT-{totalAntes + 2:D3}", moto.Codigo);
        Assert.Equal(totalAntes + 2, Recurso.TotalCreados);
    }
}