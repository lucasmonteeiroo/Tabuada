Console.Write("Digite um número para consultar sua tabuada: ");
int n = Convert.ToInt32(Console.ReadLine());

Console.WriteLine("\n_____ TABUADA _____\n");

int m = 0;
int produto;

while (m <= 10)
{
    produto = n * m;
    Console.WriteLine($"{n} vezes {m} resulta em {produto}");
    m += 1;
}
