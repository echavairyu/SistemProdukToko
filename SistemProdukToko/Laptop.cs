public class Laptop : Elektronik
{
    public Laptop(string nama, double harga, int garansi)
        : base(nama, harga, garansi) { }

    public void InstallSoftware()
    {
        Console.WriteLine($"Menginstall software di laptop {nama}...");
    }

    public override string Kategori()
    {
        return "Laptop";
    }
}