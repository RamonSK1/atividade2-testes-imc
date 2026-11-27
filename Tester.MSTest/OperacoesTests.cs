using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tester.Core;

namespace Tester.MSTest;

[TestClass]
public class OperacoesTests
{
    [DataTestMethod]
    [DataRow(10.0, 20.0, 30.0)]
    [DataRow(1.0, 2.0, 3.0)]
    [DataRow(-5.0, 2.0, -3.0)]
    [DataRow(1.5, 2.5, 4.0)]
    public void SomarDoisNumeros_RetornaResultado(double primeiroNumero, double segundoNumero, double esperado)
    {
        // Arrange: valores recebidos pelo DataRow.

        // Act
        double resultado = Operacoes.Somar(primeiroNumero, segundoNumero);

        // Assert
        Assert.AreEqual(esperado, resultado, 0.0000000001);
    }

    [DataTestMethod]
    [DataRow(10.0, 20.0, 200.0)]
    [DataRow(2.0, 3.0, 6.0)]
    [DataRow(-5.0, 2.0, -10.0)]
    [DataRow(8.0, 0.0, 0.0)]
    public void MultiplicarDoisNumeros_RetornaResultado(double primeiroNumero, double segundoNumero, double esperado)
    {
        // Arrange: valores recebidos pelo DataRow.

        // Act
        double resultado = Operacoes.Multiplicar(primeiroNumero, segundoNumero);

        // Assert
        Assert.AreEqual(esperado, resultado, 0.0000000001);
    }
}
