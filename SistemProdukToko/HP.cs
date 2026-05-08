public class HP : Elektronik
{
    public HP(string nama, double harga, int garansi)
        : base(nama, harga, garansi) { }

    public void Telepon()
    {
        Console.WriteLine($"Menelepon menggunakan {nama}...");
    }

    public override string Kategori()
    {
        return "HP";
    }
}