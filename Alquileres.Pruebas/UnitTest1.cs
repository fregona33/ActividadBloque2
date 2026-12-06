using Alquileres;
using Xunit;
using Assert = NUnit.Framework.Assert;

namespace Alquileres.Pruebas;



public class PruebasAlquileres
{
    [Xunit.Theory]
    [InlineData(1, 40)]
    [InlineData(3, 120)]
    public void PrecioCoche_MultiplicaTarifaPorDias(int dias, int esperado)
    {
        Coche coche = new Coche("Seat Ibiza", 5);

        decimal precio = coche.Precio(dias);

        Assert.Equals((decimal)esperado, precio);
    }

    [Test]
    public void Test1()
    {
        
    }
}