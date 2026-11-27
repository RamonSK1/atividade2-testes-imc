# Relatório de resumo dos testes — Atividade 2

## 1. Objetivo
Verificar, por meio de testes unitários, se as operações matemáticas e a calculadora de IMC funcionam corretamente, validam entradas e classificam o resultado nas faixas previstas para adultos.

## 2. Ambiente de testes
- Linguagem: C#
- Plataforma: .NET 8 (SDK/runtime 8.0.24, conforme saída do terminal)
- Frameworks: xUnit e MSTest
- Biblioteca testada: `Tester.Core`
- Execução: `dotnet test`

## 3. Escopo e cenários
- Soma e multiplicação da classe `Operacoes`, incluindo valores negativos, decimais e multiplicação por zero.
- Cálculo do IMC com peso e altura válidos.
- Rejeição de peso igual a zero, negativo, NaN ou infinito.
- Rejeição de altura igual a zero, negativa, NaN ou infinita.
- Classificação nos limites e intervalos: abaixo do peso, eutrofia, sobrepeso e obesidade graus I, II e III.
- Rejeição de IMC igual a zero, negativo, NaN ou infinito.

## 4. Resultados da execução

Os dois projetos foram executados no ambiente local do aluno, e ambos finalizaram com êxito.

| Framework | Total | Aprovados | Reprovados | Ignorados | Duração |
|---|---:|---:|---:|---:|---:|
| xUnit | 33 | 33 | 0 | 0 | 4,3 s |
| MSTest | 33 | 33 | 0 | 0 | 1,9 s |
| **Total** | **66** | **66** | **0** | **0** | **6,2 s** |

### Comandos utilizados

```bash
dotnet test Tester.XUnit/Tester.XUnit.csproj
dotnet test Tester.MSTest/Tester.MSTest.csproj
```

### Saída resumida registrada

**xUnit**
```text
Resumo do teste: total: 33; falhou: 0; bem-sucedido: 33; ignorado: 0; duração: 4,3s
Construir êxito
```

**MSTest**
```text
Resumo do teste: total: 33; falhou: 0; bem-sucedido: 33; ignorado: 0; duração: 1,9s
Construir êxito
```

## 5. Análise dos resultados
Todos os testes executados foram aprovados. Não foram registradas falhas nem testes ignorados. Os resultados indicam que, para os cenários cobertos, os métodos de soma, multiplicação, cálculo do IMC, validação de entradas e classificação retornaram os resultados esperados ou lançaram as exceções previstas.

## 6. Conclusão
A atividade foi implementada com dois frameworks de testes unitários: xUnit e MSTest. Ambos executaram 33 testes com sucesso, totalizando 66 execuções aprovadas e nenhuma reprovação. Assim, os cenários previstos no escopo foram validados no ambiente .NET 8.
