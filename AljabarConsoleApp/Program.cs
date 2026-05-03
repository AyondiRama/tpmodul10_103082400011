// Import namespace dari AljabarLibraries
using AljabarLibraries;

// Namespace untuk console application
namespace AljabarConsoleApp;

// Class Program yang berisi method Main
class Program
{
    // Method Main adalah entry point dari console application
    static void Main()
    {
        // Membuat instance class Aljabar untuk mengakses method-methodnya
        Aljabar aljabar = new Aljabar();
         
        Console.WriteLine("--- Contoh 1: Akar Persamaan Kuadrat ---");
        Console.WriteLine("Persamaan: x² - 3x - 10 = 0");
        Console.WriteLine("(Koefisien: a=1, b=-3, c=-10)");

        // Membuat array untuk menyimpan koefisien persamaan kuadrat
        double[] persamaanKuadrat = { 1, -3, -10 };

        // Memanggil method AkarPersamaanKuadrat dengan parameter array
        double[] hasilAkar = aljabar.AkarPersamaanKuadrat(persamaanKuadrat);

        // Menampilkan hasil akar
        Console.WriteLine($"Hasil: x1 = {hasilAkar[0]}, x2 = {hasilAkar[1]}");
        Console.WriteLine();

      
        Console.WriteLine("--- Contoh 2: Hasil Kuadrat Persamaan Linear ---");
        Console.WriteLine("Persamaan: (2x - 3)²");
        Console.WriteLine("(Koefisien: a=2, b=-3)");

        // Membuat array untuk menyimpan koefisien persamaan linear
        double[] persamaanLinear = { 2, -3 };

        // Memanggil method HasilKuadrat dengan parameter array
        double[] hasilKuadrat = aljabar.HasilKuadrat(persamaanLinear);

        // Menampilkan hasil dengan format yang jelas
        Console.WriteLine($"Hasil: {hasilKuadrat[0]}x² + ({hasilKuadrat[1]})x + {hasilKuadrat[2]}");
        Console.WriteLine($"Atau: {hasilKuadrat[0]}x² {hasilKuadrat[1]}x + {hasilKuadrat[2]}");
        Console.WriteLine();

        // Menampilkan penjelasan proses perhitungan
        Console.WriteLine("--- Penjelasan Rumus ---");
        Console.WriteLine("(ax + b)² = a²x² + 2abx + b²");
        Console.WriteLine($"({persamaanLinear[0]}x + ({persamaanLinear[1]}))² = ");
        Console.WriteLine($"  {Math.Pow(persamaanLinear[0], 2)}x² + {2 * persamaanLinear[0] * persamaanLinear[1]}x + {Math.Pow(persamaanLinear[1], 2)}");
        Console.WriteLine();

       
    }
}
