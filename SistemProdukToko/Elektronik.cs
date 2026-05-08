public class Elektronik : Produk
{
    public int garansi;

    public Elektronik(string nama, double harga, int garansi)
        : base(nama, harga)
    {
        this.garansi = garansi;
    }

    public void CekGaransi()
    {
        Console.WriteLine($"Garansi {nama}: {garansi} tahun");
    }

    public override string Kategori()
    {
        return "Elektronik";
    }
}