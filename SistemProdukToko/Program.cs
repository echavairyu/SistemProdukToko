using System;

class Program
{
    static void Main(string[] args)
    {
        // a. Buat objek toko
        Toko toko = new Toko();

        // b. Buat objek produk
        Laptop laptop = new Laptop("ASUS VivoBook", 8500000, 2);
        HP hp = new HP("Samsung Galaxy A55", 4200000, 1);
        Snack snack = new Snack("Chitato", 15000, new DateTime(2025, 12, 31));
        Minuman minuman = new Minuman("Teh Botol", 5000, new DateTime(2025, 6, 30));

        // c. Tambahkan ke toko
        toko.TambahProduk(laptop);
        toko.TambahProduk(hp);
        toko.TambahProduk(snack);
        toko.TambahProduk(minuman);

        // d. Tampilkan semua data
        toko.DaftarProduk();

        // e. Demonstrasikan polymorphism
        Console.WriteLine("\n===== SOAL 1: Kategori() pada Laptop & Snack =====");
        Console.WriteLine("Kategori Laptop : " + laptop.Kategori());
        Console.WriteLine("Kategori Snack  : " + snack.Kategori());

        Console.WriteLine("\n===== SOAL 2: InstallSoftware() pada Laptop =====");
        laptop.InstallSoftware();

        Console.WriteLine("\n===== SOAL 3: Info Lengkap Laptop =====");
        laptop.InfoProduk();
        laptop.CekGaransi();

        Console.WriteLine("\n===== SOAL 4: Dinginkan() pada Minuman =====");
        minuman.Dinginkan();

        // f. Soal 5 - Polymorphism: variabel Produk isi objek HP
        Console.WriteLine("\n===== SOAL 5: Variabel Produk berisi objek HP =====");
        Produk produkHP = new HP("Xiaomi Redmi 13", 2800000, 1);
        Console.WriteLine("Kategori : " + produkHP.Kategori());

        Console.WriteLine("\n===== SOAL 6: Kesimpulan =====");
        Console.WriteLine("Polymorphism memungkinkan method Kategori() dipanggil");
        Console.WriteLine("sesuai tipe objek aslinya, bukan tipe variabelnya.");
    }
}