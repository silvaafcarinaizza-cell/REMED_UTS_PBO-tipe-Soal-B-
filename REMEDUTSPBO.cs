using System.Runtime.CompilerServices;

abstract class PesananKopi
{

    private string namaPelanggan;
    private string nomorAntrian;
    private string menuKopi;

    public string NamaPelanggan
    {
        get { return namaPelanggan; }
        set { namaPelanggan = value; }
    }

    public string NomorAntrian
    {
        get { return nomorAntrian; }
        set { nomorAntrian = value; }
    }

    public string MenuKopi
    {
        get { return menuKopi; }
        set { menuKopi = value; }
    }
    public PesananKopi(string nama, string no, string menu)
    {
        NamaPelanggan = nama;
        NomorAntrian = no;
        MenuKopi = menu;
    }
    public void TampilkanInfo()
    {
        Console.WriteLine($"Nama: {NamaPelanggan} | Nomor: {NomorAntrian} | Menu: {MenuKopi}");
    }

    public abstract int HitungTotalBayar(int jumlahPesanan);
}

class PesananDineIn : PesananKopi
{
    public int hargaPerCup;

    public PesananDineIn(string nama, string no, string menu, int harga)
        : base(nama, no, menu)
    {
        hargaPerCup = harga;
    }

    public override int HitungTotalBayar(int jumlahPesanan)
    {
        return jumlahPesanan * hargaPerCup;
    }
}


class PesananTakeAway : PesananKopi
{
    public int hargaPerCup;
    public int biayaKemasan;

    public PesananTakeAway(string nama, string no, string menu, int harga, int kemasan)
        : base(nama, no, menu)
    {
        hargaPerCup = harga;
        biayaKemasan = kemasan;
    }
    public override int HitungTotalBayar(int jumlahPesanan)
    {
        return (jumlahPesanan * hargaPerCup) + biayaKemasan;
    }
}

class Program
{
    static void Main(string[] args)
    {
        PesananTakeAway takeaway = new PesananTakeAway(
            "Siti",
            "A01",
            "Latte",
            50000,
            43000
        );

        int jumlahPesanan = 2;

        takeaway.TampilkanInfo();

        int total = takeaway.HitungTotalBayar(jumlahPesanan);

        Console.WriteLine($"Total: Rp {total}");


    }
}