/* Crie um array para 6 números inteiros (digitados pelo usuário) e exiba todos usando for . */

// Extra: Usando Foreach, .length propriedades do array e .MAP

/*
int[] numeros = Enumerable.Range(1, 6)
            .Select(i =>
            {
                Console.Write($"Digite o {i}º número: ");
                return int.Parse(Console.ReadLine()!);
            })
            .ToArray();

Console.WriteLine("\nNúmeros digitados:");

numeros
    .Select(n => $"Número: {n}")
    .ToList()
    .ForEach(Console.WriteLine);

*/

// Mudanças: uso do .Select para ler os números e formatar a saída, e uso do .ForEach para exibir os números.