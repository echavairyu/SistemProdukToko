public class Snack : Makanan
{
    public Snack(string nama, double harga, DateTime tanggalKadaluarsa)
        : base(nama, harga, tanggalKadaluarsa) { }

    public void Makan()
    {
        Console.WriteLine($"Memakan snack {nama}... Yummy!");
    }

    public override string Kategori()
    {
        return "Snack";
    }
}