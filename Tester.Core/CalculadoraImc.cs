namespace Tester.Core;

/// <summary>
/// Calculadora de IMC para adultos, com classificação baseada nas faixas
/// tradicionalmente utilizadas pela ABESO.
/// </summary>
public static class CalculadoraImc
{
    public static void ValidarPeso(double peso)
    {
        if (!double.IsFinite(peso) || peso <= 0)
            throw new ArgumentOutOfRangeException(nameof(peso), "O peso deve ser um número finito maior que zero.");
    }

    public static void ValidarAltura(double altura)
    {
        if (!double.IsFinite(altura) || altura <= 0)
            throw new ArgumentOutOfRangeException(nameof(altura), "A altura deve ser um número finito maior que zero.");
    }

    public static double CalcularImc(double peso, double altura)
    {
        ValidarPeso(peso);
        ValidarAltura(altura);

        return peso / (altura * altura);
    }

    public static string ClassificarImc(double imc)
    {
        if (!double.IsFinite(imc) || imc <= 0)
            throw new ArgumentOutOfRangeException(nameof(imc), "O IMC deve ser um número finito maior que zero.");

        if (imc < 18.5)
            return "Abaixo do peso";
        if (imc < 25.0)
            return "Eutrofia";
        if (imc < 30.0)
            return "Sobrepeso";
        if (imc < 35.0)
            return "Obesidade grau I";
        if (imc < 40.0)
            return "Obesidade grau II";

        return "Obesidade grau III";
    }
}
