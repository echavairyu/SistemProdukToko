public class Produk
{
    public string nama;
    public double harga;

    public Produk(string nama, double harga)
    {
        this.nama = nama;
        this.harga = harga;
    }

    public virtual void InfoProduk()
    {
        Console.WriteLine($"Nama  : {nama}");
        Console.WriteLine($"Harga : Rp{harga:N0}");
        Console.WriteLine($"Kategori: {Kategori()}");
    }

    public virtual string Kategori()
    {
        return "Produk Umum";
    }
}