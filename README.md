# Atividade 2 — Testes unitários da Calculadora de IMC

Projeto demonstrativo com uma biblioteca (`Tester.Core`) e dois projetos de testes: xUnit e MSTest.

## Requisitos
- .NET 8 SDK
- Acesso à internet na primeira execução para restaurar os pacotes NuGet

## Estrutura
- `Tester.Core`: implementação da calculadora de IMC e da classe `Operacoes` fornecida no material do SENAI.
- `Tester.XUnit`: testes usando `[Fact]`, `[Theory]` e `[InlineData]`.
- `Tester.MSTest`: testes usando `[TestClass]`, `[DataTestMethod]` e `[DataRow]`.

## Como executar

Na pasta raiz do projeto:

```bash
dotnet test Tester.XUnit/Tester.XUnit.csproj
dotnet test Tester.MSTest/Tester.MSTest.csproj
```

Para compilar a biblioteca:

```bash
dotnet build Tester.Core/Tester.Core.csproj
```

## Funcionalidades testadas
- Classe `Operacoes`: soma e multiplicação, conforme o exemplo do material SENAI.\n- Cálculo do IMC: peso dividido pela altura ao quadrado.
- Validação de peso e altura: devem ser finitos e maiores que zero.
- Classificação do IMC para adultos:
  - abaixo de 18,5: Abaixo do peso;
  - de 18,5 a menos de 25: Eutrofia;
  - de 25 a menos de 30: Sobrepeso;
  - de 30 a menos de 35: Obesidade grau I;
  - de 35 a menos de 40: Obesidade grau II;
  - 40 ou mais: Obesidade grau III.
- Valores inválidos para classificação.

## Observação
As faixas são aplicadas à classificação de adultos. O IMC é um indicador de triagem e não substitui avaliação profissional. Confira a tabela de referência indicada pelo material didático/professor antes da entrega, caso ele utilize nomenclatura ou limites diferentes.
