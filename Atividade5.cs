/* Crie um array para 5 números (digitado pelo usuário) e mostre qual é o maior valor digitado */

// Extra: Usando Foreach, .length propriedades do array e .MAP

/*
int[] numeros = Enumerable.Range(1, 5)
    .Select(i =>
    {
        Console.Write($"Digite o {i}º número: ");
        return int.Parse(Console.ReadLine()!);
    })
    .ToArray();

int maior = numeros.Max();

Console.WriteLine($"O maior valor digitado é: {maior}");
*/

// Mudanças: uso do .Select para ler os números, uso do .Max para encontrar o maior número, e uso do .length para evitar hardcoding do número de elementos do array.