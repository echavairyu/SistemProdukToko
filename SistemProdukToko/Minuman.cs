public class Minuman : Makanan
{
    public Minuman(string nama, double harga, DateTime tanggalKadaluarsa)
        : base(nama, harga, tanggalKadaluarsa) { }

    public void Dinginkan()
    {
        Console.WriteLine($"Mendinginkan {nama} di kulkas...");
    }

    public override string Kategori()
    {
        return "Minuman";
    }
}