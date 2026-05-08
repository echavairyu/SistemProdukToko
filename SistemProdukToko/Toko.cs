using System.Collections.Generic;

public class Toko
{
    private List<Produk> daftarProduk = new List<Produk>();

    public void TambahProduk(Produk produk)
    {
        daftarProduk.Add(produk);
        Console.WriteLine($"Produk '{produk.nama}' berhasil ditambahkan.");
    }

    public void DaftarProduk()
    {
        Console.WriteLine("\n===== DAFTAR PRODUK TOKO =====");
        foreach (var p in daftarProduk)
        {
            p.InfoProduk();
            Console.WriteLine("------------------------------");
        }
    }
}