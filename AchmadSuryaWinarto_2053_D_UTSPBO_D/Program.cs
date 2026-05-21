using System;
using System.Collections.Generic;
using System.Text;
using AchmadSuryaWinarto_2053_D_UTSPBO_D;

//Nama: Achmad Surya Winarto (252410102053) Soal: D

//Buat Objek
PaketHemat pahe = new PaketHemat(20000, "Achmad Surya", 10 , "Ayam Hot Lava", 2);
PaketPrasmanan papras = new PaketPrasmanan(90000, 15000, "Grup Ciki", 2, "Iga bakar", 2 );
RiwayatPesanan history = new RiwayatPesanan("Paket Hemat",2, "21-5-2026");
RiwayatPesanan history1 = new RiwayatPesanan("Paket Prasmanan", 2, "21-5-2026");

//Menampilkan
history.tambahPesanan();
Console.WriteLine("=====================================================================");
pahe.tampilInfo();
Console.WriteLine($"Total Bill : {pahe.hitungTotalBill(2, 20000)}");
history.cetakriwayat("Paket Hemat" , 2, "21-5-2026");
Console.WriteLine("=====================================================================\n\n");

history1.tambahPesanan();
Console.WriteLine("=====================================================================");
papras.tampilInfo();
Console.WriteLine($"Total Bill : {papras.hitungTotalBill(2, 90000)}");
history1.cetakriwayat("Paket Prasmanan", 2, "21-5-2026");
Console.WriteLine("=====================================================================");




