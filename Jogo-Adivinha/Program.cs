Console.WriteLine("==== Jogo de adivinhação ====\n");

Random ranger = new Random();
int numeroSecreto = ranger.Next(1, 11);

int tentativas = 0;
int tentativaMax = 5;
int palpite;

do
{

    Console.WriteLine("Digite o seu palpite: ");
    palpite = int.Parse(Console.ReadLine()!);

    int numeroNovo = palpite;
    
    if (numeroNovo < numeroSecreto )
    {
        Console.WriteLine($"O palpite é menor ");
    }
    if (numeroNovo > numeroSecreto)
    {
        Console.WriteLine("O palpite é maior");
    }

    if (palpite == numeroSecreto)
    {
        Console.WriteLine($"Parabens!!! Você acertou o numero secreto é {numeroSecreto}");
        break;
    }

    tentativas++;

    if (tentativas >= tentativaMax)
    {
        Console.WriteLine($"Número de tentativas excedidos {tentativas}");
        break;
    }

   

} while (palpite != numeroSecreto);


