using System.Globalization;

namespace BeecrowdCSharp.Solutions.Iniciante;

public class P1002AreaDoCirculo
{
    public static void Executar()
    {
        double pi = 3.14159;
        double raio = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
        double area = pi * Math.Pow(raio, 2);

        Console.WriteLine($"A={area.ToString("F4", CultureInfo.InvariantCulture)}");
    }
}