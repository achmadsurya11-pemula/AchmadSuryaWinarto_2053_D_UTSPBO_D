using System;
using System.Collections.Generic;
using System.Text;

//Nama: Achmad Surya Winarto (252410102053) Soal: D

namespace AchmadSuryaWinarto_2053_D_UTSPBO_D
{
    public abstract class PesananMakanan
    {
        protected string namaPemesan { get; set; }
        protected int nomorMeja { get; set; }
        protected string menuUtama { get; set; }

        protected int jumlahPorsi { get; set; } //untuk hitungan pada method totalBill

        //masih kurang paham penggunaan get-set di atribut private ;(
        //saya menggunakan protected agar bisa tetap dijalankan (izin mas)

        public PesananMakanan(string namaPemesan, int nomorMeja, string menuUtama, int jumlahPorsi)
        {
            this.namaPemesan = namaPemesan;
            this.nomorMeja = nomorMeja;
            this.menuUtama = menuUtama;
            this.jumlahPorsi = jumlahPorsi;
        }

        public void tampilInfo()
        {
            Console.WriteLine($"Pemesan: {namaPemesan} | Meja: {nomorMeja} | Menu: {menuUtama}");
        }

        public abstract double hitungTotalBill(int jumlahPorsi, int hargaPerPorsi);
    }

    public class PaketHemat : PesananMakanan
    {
        public int hargaPerPorsi { get; set; }

        public PaketHemat(int hargaPerPorsi, string namaPemesan, int nomorMeja, string menuUtama, int jumlahPorsi) : base(namaPemesan, nomorMeja, menuUtama, jumlahPorsi)
        {
            this.hargaPerPorsi = hargaPerPorsi;
        }

        public override double hitungTotalBill(int jumlahPorsi, int hargaPerPorsi)
        {
            double total = jumlahPorsi * hargaPerPorsi;
            return total;
        }
    }

    public class PaketPrasmanan : PesananMakanan
    {
        public int hargaPerPorsi { get; set; }
        public int biayaService { get; set; }

        public PaketPrasmanan(int hargaPerPorsi, int biayaService, string namaPemesan, int nomorMeja, string menuUtama, int jumlahPorsi) : base(namaPemesan, nomorMeja, menuUtama, jumlahPorsi)
        {
            this.hargaPerPorsi = hargaPerPorsi;
            this.biayaService = biayaService;
        }

        public override double hitungTotalBill(int jumlahPorsi, int hargaPerPorsi)
        {
            double total = (jumlahPorsi * hargaPerPorsi) + biayaService;
            return total;

        }
    }

    public class RiwayatPesanan
    {
        public string kategoriPaket { get; set; }
        public int jumlahPorsi { get; set; }
        public string tanggalPesan { get; set; }

        public RiwayatPesanan(string kategoriPaket, int jumlahPorsi, string tanggalPesan)
        {
            this.kategoriPaket = kategoriPaket;
            this.jumlahPorsi = jumlahPorsi;
            this.tanggalPesan = tanggalPesan;
        }

        //Composition kurang paham :(

        public void cetakriwayat(string kategoriPaket, int jumlahPorsi, string tanggalPesan)
        {
            Console.WriteLine($"1. {kategoriPaket} | {jumlahPorsi} porsi | {tanggalPesan}");
        }

        public void tambahPesanan()
        {
            Console.WriteLine($"Pesanan berhasil ditambahkan!!");
        }

    }
}
