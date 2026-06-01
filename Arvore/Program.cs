using System;

class No
{
    public string Texto;
    public No Esquerda;
    public No Direita;

    public No(string texto)
    {
        Texto = texto;
    }

    public bool EhFolha()
    {
        return Esquerda == null && Direita == null;
    }
}

class Program
{
    static void Main()
    {

        No raiz = new No("Vive na água?");

        raiz.Direita = new No("Peixe");
        raiz.Esquerda = new No("Possui quatro patas?");

        raiz.Esquerda.Direita = new No("Cachorro");
        raiz.Esquerda.Esquerda = new No("Cobra");

        Console.WriteLine("=== JOGO DE ADIVINHAÇÃO ===");

        string opcao;

        do
        {
            Console.WriteLine("\nPense em um animal e eu tentarei adivinhar!");
            Jogar(ref raiz);

            Console.Write("\nDeseja jogar novamente? (S/N): ");
            opcao = Console.ReadLine().ToUpper();

        } while (opcao == "S");

        Console.WriteLine("Obrigado por jogar!");
    }

    static void Jogar(ref No raiz)
    {
        No atual = raiz;
        No pai = null;
        bool veioDaDireita = false;

        while (!atual.EhFolha())
        {
            Console.Write(atual.Texto + " (S/N): ");
            string resposta = Console.ReadLine().ToUpper();

            pai = atual;

            if (resposta == "S")
            {
                atual = atual.Direita;
                veioDaDireita = true;
            }
            else
            {
                atual = atual.Esquerda;
                veioDaDireita = false;
            }
        }

        Console.Write($"O animal é um(a) {atual.Texto}? (S/N): ");
        string acerto = Console.ReadLine().ToUpper();

        if (acerto == "S")
        {
            Console.WriteLine("Acertei!");
        }
        else
        {
            Console.Write("Qual era o animal? ");
            string novoAnimal = Console.ReadLine();

            Console.Write($"Digite uma pergunta que diferencie {novoAnimal} de {atual.Texto}: ");
            string pergunta = Console.ReadLine();

            Console.Write($"Para {novoAnimal}, a resposta é SIM? (S/N): ");
            string resposta = Console.ReadLine().ToUpper();

            No novaPergunta = new No(pergunta);
            No animalNovo = new No(novoAnimal);
            No animalAntigo = new No(atual.Texto);

            if (resposta == "S")
            {
                novaPergunta.Direita = animalNovo;
                novaPergunta.Esquerda = animalAntigo;
            }
            else
            {
                novaPergunta.Esquerda = animalNovo;
                novaPergunta.Direita = animalAntigo;
            }

            if (pai == null)
            {
                raiz = novaPergunta;
            }
            else if (veioDaDireita)
            {
                pai.Direita = novaPergunta;
            }
            else
            {
                pai.Esquerda = novaPergunta;
            }

            Console.WriteLine("Aprendi um novo animal!");
        }
    }
}