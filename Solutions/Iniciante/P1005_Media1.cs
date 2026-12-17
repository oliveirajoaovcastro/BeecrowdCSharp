using System.Globalization;

namespace BeecrowdCSharp.Solutions.Iniciante;

public class P1005Media1
{
    public static void Executar()
    {
        double a = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
        double b = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
        double media = ((a * 3.5) + (b * 7.5)) / 11.0;
        Console.WriteLine($"MEDIA = {media.ToString("F5", CultureInfo.InvariantCulture)}");
    }
}