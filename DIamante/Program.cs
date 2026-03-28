namespace DIamante;

class Program
{
    static void Main(string[] args)
    {
        Console.Write("Digite o numero para verificar o diamante: ");
        int numero = Convert.ToInt32(Console.ReadLine());

        int numeroEspaco = Convert.ToInt32(numero / 2 - 0.5);
        int tamanho = numeroEspaco;
        int quantidadeX = 1;

        for (int i = 0; i <= tamanho; i++)
        {
            for (int j = 0; j <= numeroEspaco; j++)
            {
                System.Console.Write(" ");
            }
            for (int x = 0; x < quantidadeX; x++)
            {
                System.Console.Write("x");
            }
            System.Console.WriteLine("  ");
            quantidadeX += 2;
            numeroEspaco--;
        }
        quantidadeX -= 2;
        numeroEspaco++;
        for (int i = 0; i <= tamanho; i++)
        {
            quantidadeX -= 2;
            numeroEspaco++;

            for (int j = 0; j <= numeroEspaco; j++)
            {
                System.Console.Write(" ");
            }
            for (int x = 0; x < quantidadeX; x++)
            {
                System.Console.Write("x");
            }
            System.Console.WriteLine("  ");
        }
    }

}
