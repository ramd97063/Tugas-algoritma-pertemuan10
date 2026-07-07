using System;
using System.Collections.Generic;

public abstract class Senjata
{
    public string Nama { get; set; }

    public Senjata(string nama)
    {
        Nama = nama;
    }

    public abstract void Gunakan();
    public abstract void TampilkanInfo();
}


public class Pedang : Senjata
{
    public int Ketajaman { get; set; }
    public Pedang(string nama, int ketajaman) : base(nama) { Ketajaman = ketajaman; }

    public override void Gunakan()
    {
        Console.WriteLine($"{Nama} diayunkan untuk menebas! Ketajaman: {Ketajaman}/10");
    }
    public override void TampilkanInfo()
    {
        Console.WriteLine($"[Jenis: Pedang] Nama: {Nama} | Ketajaman: {Ketajaman}");
    }
}

public class Busur : Senjata
{
    public int JarakEfektif { get; set; }
    public Busur(string nama, int jarak) : base(nama) { JarakEfektif = jarak; }

    public override void Gunakan()
    {
        Console.WriteLine($"{Nama} ditarik lalu dilepas — panah terbang sejauh {JarakEfektif} meter!");
    }
    public override void TampilkanInfo()
    {
        Console.WriteLine($"[Jenis: Busur] Nama: {Nama} | Jarak: {JarakEfektif} m");
    }
}

public class TongkatSihir : Senjata
{
    public string Elemen { get; set; }
    public TongkatSihir(string nama, string elemen) : base(nama) { Elemen = elemen; }

    public override void Gunakan()
    {
        Console.WriteLine($"{Nama} memancarkan serangan unsur: {Elemen}!");
    }
    public override void TampilkanInfo()
    {
        Console.WriteLine($"[Jenis: Tongkat Sihir] Nama: {Nama} | Elemen: {Elemen}");
    }
}


class Program
{
    static void Main(string[] args)
    {

        List<Senjata> daftarSenjata = new List<Senjata>
        {
            new Pedang("Pedang Cahaya", 9),
            new Busur("Busur Angin", 35),
            new TongkatSihir("Tongkat Api Kuno", "Api")
        };

        Console.WriteLine("===  POLIMORFISME RUNTIME BY RAMDANI (RESOLUSI HEAP) ===");
        foreach (Senjata senjata in daftarSenjata)
        {
            senjata.TampilkanInfo();
            senjata.Gunakan();
            Console.WriteLine("----------------------------------------");
        }
    }
}