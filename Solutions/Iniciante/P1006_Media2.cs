using System.Globalization;

namespace BeecrowdCSharp.Solutions.Iniciante;

public class P1006Media2
{
    public static void Executar()
    {
        double a = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
        double b = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
        double c = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
        double media = ((a * 2) + (b * 3) + (c * 5)) / 10.0;
        Console.WriteLine($"MEDIA = {media.ToString("F1", CultureInfo.InvariantCulture)}");
    }
}