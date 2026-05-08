public class Makanan : Produk
{
    public DateTime tanggalKadaluarsa;

    public Makanan(string nama, double harga, DateTime tanggalKadaluarsa)
        : base(nama, harga)
    {
        this.tanggalKadaluarsa = tanggalKadaluarsa;
    }

    public void CekKadaluarsa()
    {
        if (DateTime.Now > tanggalKadaluarsa)
            Console.WriteLine($"{nama} sudah KADALUARSA!");
        else
            Console.WriteLine($"{nama} masih layak, kadaluarsa: {tanggalKadaluarsa:dd/MM/yyyy}");
    }

    public override string Kategori()
    {
        return "Makanan";
    }
}