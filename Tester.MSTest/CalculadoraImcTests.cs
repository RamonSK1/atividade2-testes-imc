using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tester.Core;

namespace Tester.MSTest;

[TestClass]
public class CalculadoraImcTests
{
    [DataTestMethod]
    [DataRow(70.0, 1.75, 22.857142857142858)]
    [DataRow(80.0, 2.00, 20.0)]
    [DataRow(60.0, 1.50, 26.666666666666668)]
    public void CalcularImc_ComPesoEAlturaValidos_RetornaResultado(double peso, double altura, double esperado)
    {
        // Arrange: os valores são fornecidos pelo DataRow.

        // Act
        double resultado = CalculadoraImc.CalcularImc(peso, altura);

        // Assert
        Assert.AreEqual(esperado, resultado, 0.0000000001);
    }

    [DataTestMethod]
    [DataRow(0.0)]
    [DataRow(-1.0)]
    [DataRow(double.NaN)]
    [DataRow(double.PositiveInfinity)]
    public void CalcularImc_ComPesoInvalido_LancaExcecao(double peso)
    {
        Assert.ThrowsException<ArgumentOutOfRangeException>(() => CalculadoraImc.CalcularImc(peso, 1.70));
    }

    [DataTestMethod]
    [DataRow(0.0)]
    [DataRow(-1.0)]
    [DataRow(double.NaN)]
    [DataRow(double.PositiveInfinity)]
    public void CalcularImc_ComAlturaInvalida_LancaExcecao(double altura)
    {
        Assert.ThrowsException<ArgumentOutOfRangeException>(() => CalculadoraImc.CalcularImc(70, altura));
    }

    [DataTestMethod]
    [DataRow(18.49, "Abaixo do peso")]
    [DataRow(18.5, "Eutrofia")]
    [DataRow(24.99, "Eutrofia")]
    [DataRow(25.0, "Sobrepeso")]
    [DataRow(29.99, "Sobrepeso")]
    [DataRow(30.0, "Obesidade grau I")]
    [DataRow(34.99, "Obesidade grau I")]
    [DataRow(35.0, "Obesidade grau II")]
    [DataRow(39.99, "Obesidade grau II")]
    [DataRow(40.0, "Obesidade grau III")]
    public void ClassificarImc_ComDiferentesFaixas_RetornaClassificacaoCorreta(double imc, string esperado)
    {
        // Arrange: IMC e classificação esperada são fornecidos pelo DataRow.

        // Act
        string resultado = CalculadoraImc.ClassificarImc(imc);

        // Assert
        Assert.AreEqual(esperado, resultado);
    }

    [DataTestMethod]
    [DataRow(0.0)]
    [DataRow(-2.0)]
    [DataRow(double.NaN)]
    [DataRow(double.PositiveInfinity)]
    public void ClassificarImc_ComValorInvalido_LancaExcecao(double imc)
    {
        Assert.ThrowsException<ArgumentOutOfRangeException>(() => CalculadoraImc.ClassificarImc(imc));
    }
}
