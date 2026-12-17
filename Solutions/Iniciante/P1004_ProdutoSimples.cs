namespace BeecrowdCSharp.Solutions.Iniciante;

public class P1004ProdutoSimples
{
    public static void Executar()
    {
        int a = int.Parse(Console.ReadLine());
        int b = int.Parse(Console.ReadLine());
        int prod = a * b;
        Console.WriteLine($"PROD = {prod}");
    }
}