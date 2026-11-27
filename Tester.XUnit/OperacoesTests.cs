using Tester.Core;
using Xunit;

namespace Tester.XUnit;

public class OperacoesTests
{
    [Theory]
    [InlineData(10, 20, 30)]
    [InlineData(1, 2, 3)]
    [InlineData(-5, 2, -3)]
    [InlineData(1.5, 2.5, 4)]
    public void SomarDoisNumeros_RetornaResultado(double primeiroNumero, double segundoNumero, double esperado)
    {
        // Arrange: valores recebidos pelo InlineData.

        // Act
        double resultado = Operacoes.Somar(primeiroNumero, segundoNumero);

        // Assert
        Assert.Equal(esperado, resultado, 10);
    }

    [Theory]
    [InlineData(10, 20, 200)]
    [InlineData(2, 3, 6)]
    [InlineData(-5, 2, -10)]
    [InlineData(8, 0, 0)]
    public void MultiplicarDoisNumeros_RetornaResultado(double primeiroNumero, double segundoNumero, double esperado)
    {
        // Arrange: valores recebidos pelo InlineData.

        // Act
        double resultado = Operacoes.Multiplicar(primeiroNumero, segundoNumero);

        // Assert
        Assert.Equal(esperado, resultado, 10);
    }
}
