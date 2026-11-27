using Tester.Core;
using Xunit;

namespace Tester.XUnit;

public class CalculadoraImcTests
{
    [Theory]
    [InlineData(70, 1.75, 22.857142857142858)]
    [InlineData(80, 2.00, 20.0)]
    [InlineData(60, 1.50, 26.666666666666668)]
    public void CalcularImc_ComPesoEAlturaValidos_RetornaResultado(double peso, double altura, double esperado)
    {
        // Arrange: os valores são fornecidos pelo InlineData.

        // Act
        double resultado = CalculadoraImc.CalcularImc(peso, altura);

        // Assert
        Assert.Equal(esperado, resultado, 10);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(double.NaN)]
    [InlineData(double.PositiveInfinity)]
    public void CalcularImc_ComPesoInvalido_LancaExcecao(double peso)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => CalculadoraImc.CalcularImc(peso, 1.70));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(double.NaN)]
    [InlineData(double.PositiveInfinity)]
    public void CalcularImc_ComAlturaInvalida_LancaExcecao(double altura)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => CalculadoraImc.CalcularImc(70, altura));
    }

    [Theory]
    [InlineData(18.49, "Abaixo do peso")]
    [InlineData(18.5, "Eutrofia")]
    [InlineData(24.99, "Eutrofia")]
    [InlineData(25.0, "Sobrepeso")]
    [InlineData(29.99, "Sobrepeso")]
    [InlineData(30.0, "Obesidade grau I")]
    [InlineData(34.99, "Obesidade grau I")]
    [InlineData(35.0, "Obesidade grau II")]
    [InlineData(39.99, "Obesidade grau II")]
    [InlineData(40.0, "Obesidade grau III")]
    public void ClassificarImc_ComDiferentesFaixas_RetornaClassificacaoCorreta(double imc, string classificacaoEsperada)
    {
        // Arrange: IMC e classificação esperada são fornecidos pelo InlineData.

        // Act
        string resultado = CalculadoraImc.ClassificarImc(imc);

        // Assert
        Assert.Equal(classificacaoEsperada, resultado);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-2)]
    [InlineData(double.NaN)]
    [InlineData(double.PositiveInfinity)]
    public void ClassificarImc_ComValorInvalido_LancaExcecao(double imc)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => CalculadoraImc.ClassificarImc(imc));
    }
}
