/* Crie um array para 4 notas (digitado pelo usuário) e calcule a média final. */

// Extra: Usando Foreach, .length propriedades do array e .MAP

/*
double[] numeros = Enumerable.Range(1, 4)
    .Select(i =>
    {
        Console.Write($"Digite a {i}º nota: ");
        return double.Parse(Console.ReadLine()!);
    })
    .ToArray();

double soma = 0;

foreach (double numero in numeros)
{
    soma += numero;
}

Console.WriteLine();
Console.WriteLine("Média do aluno:");
Console.WriteLine(soma / numeros.Length);
*/

// Mudanças: uso do .Select para ler as notas, uso do foreach para calcular a soma, e uso do .length para calcular a média.