// Namespace untuk library aljabar
namespace AljabarLibraries;

// Class Aljabar yang berisi method-method untuk menghitung persamaan kuadrat dan linear
public class Aljabar
{
    // Method untuk mencari akar persamaan kuadrat dengan rumus abc
    // Parameter: persamaan - array berisi {a, b, c}
    // Return: array berisi dua nilai akar (x1 dan x2)
    public double[] AkarPersamaanKuadrat(double[] persamaan)
    {
        // Validasi input: harus memiliki 3 elemen (a, b, c)
        if (persamaan == null || persamaan.Length != 3)
        {
            // Jika input tidak valid, kembalikan array kosong
            return new double[] { };
        }

        // Ambil nilai a, b, c dari array
        double a = persamaan[0];
        double b = persamaan[1];
        double c = persamaan[2];

        // Validasi: nilai a tidak boleh nol (agar valid sebagai persamaan kuadrat)
        if (a == 0)
        {
            // Jika a = 0, kembalikan array kosong
            return new double[] { };
        }

        // Hitung diskriminan menggunakan rumus: d = b² - 4ac
        double diskriminan = (b * b) - (4 * a * c);

        // Hitung akar dari diskriminan
        double akarDiskriminan = Math.Sqrt(diskriminan);

        // Hitung x1 menggunakan rumus: x1 = (-b + √d) / (2a)
        double x1 = (-b + akarDiskriminan) / (2 * a);

        // Hitung x2 menggunakan rumus: x2 = (-b - √d) / (2a)
        double x2 = (-b - akarDiskriminan) / (2 * a);

        // Kembalikan array berisi hasil akar x1 dan x2
        return new double[] { x1, x2 };
    }

    // Method untuk menghitung hasil kuadrat dari persamaan linear
    // Parameter: persamaan - array berisi {a, b}
    // Return: array berisi koefisien hasil (ax + b)² = a²x² + 2abx + b²
    public double[] HasilKuadrat(double[] persamaan)
    {
        // Validasi input: harus memiliki 2 elemen (a, b)
        if (persamaan == null || persamaan.Length != 2)
        {
            // Jika input tidak valid, kembalikan array kosong
            return new double[] { };
        }

        // Ambil nilai a dan b dari array
        double a = persamaan[0];
        double b = persamaan[1];

        // Hitung koefisien x² menggunakan rumus: a² = a * a
        double koefisienX2 = a * a;

        // Hitung koefisien x menggunakan rumus: 2ab = 2 * a * b
        double koefisienX = 2 * a * b;

        // Hitung konstanta (suku bebas) menggunakan rumus: b² = b * b
        double konstanta = b * b;

        // Kembalikan array berisi koefisien: {a², 2ab, b²}
        return new double[] { koefisienX2, koefisienX, konstanta };
    }
}
