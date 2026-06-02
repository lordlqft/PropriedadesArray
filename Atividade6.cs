/* Crie um array para 5 números (digitado pelo usuário) e ordene os números no array, na sequencia
apresente os números ordenados, utilizar somente recursos explicados em aula. */

// Extra: Usando Foreach, .length propriedades do array e .MAP


int[] numeros = Enumerable.Range(1, 5)
    .Select(i =>
    {
        Console.Write($"Digite o {i}º número: ");
        return int.Parse(Console.ReadLine()!);
    })
    .ToArray();

Console.WriteLine();

Array.Sort(numeros);

foreach (int numero in numeros)
{
    Console.WriteLine(numero);
}


// Mudanças: uso de diversas propriedades do array para evitar hardcoding e atribuição de variáveis temporárias para facilitar a ordenação dos números.