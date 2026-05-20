using System;
using System.Security.Cryptography.X509Certificates;

namespace uts_pbo
{
    abstract class PesananTransportasi
    {
        private string namaPenumpang;

        private string idPesanan;

        private string lokasiTujuan;

        public string NamaPenumpang
        {
            get { return namaPenumpang; }
            set { namaPenumpang = value; }
        }

        public string IDPesanan
        {
            get { return idPesanan; }
            set { idPesanan = value; }
        }
        public string LokasiTujuan
        {
            get { return lokasiTujuan; }
            set { lokasiTujuan = value; }
        }

        public PesananTransportasi(string namaPenumpang, string idPesanan, string lokasiTujuan)
        {
            namaPenumpang = namaPenumpang;
            idPesanan = idPesanan;
            lokasiTujuan = lokasiTujuan;
        }
        public void tampilInfo()
        {
            Console.WriteLine($"Nama: {namaPenumpang} | ID: {idPesanan} | lokasi: {lokasiTujuan}");
        }

        public abstract int hitungTarif(int jarak);
    }

    class LayananMotor : PesananTransportasi
    {
        public int tarifPerKm;
        public int jarak;

        public LayananMotor(string namaPenumpang, string idPesanan, string lokasiTujuan, int tarifPerKm, int jarak)
            : base(namaPenumpang, idPesanan, lokasiTujuan)
        {
            tarifPerKm = tarifPerKm;
        }
        public override int hitungTarif(int jarak)
        {
            return jarak * tarifPerKm;
        }
    }

    class LayananMobil : PesananTransportasi
    {
        public int tarifPerKm;
        public int biayaTol;
        public int jarak;

        public LayananMobil(string namaPenumpang, string idPesanan, string lokasiTujuan, int tarifPerKm, int biayaTol, int jarak)
            : base(namaPenumpang, idPesanan, lokasiTujuan)
        {
            tarifPerKm = tarifPerKm;
            biayaTol = biayaTol;
            jarak = jarak;
        }

        public override int hitungTarif(int jarak)
        {
            return jarak * tarifPerKm;
        }
    }

    class RiwayatPerjalanan
    {
        public string jenisLayanan;
        public int jarak;
        public string tanggalPesan;

        public RiwayatPerjalanan(string jenisLayanan, int jarak, string tanggalPesan)
        {
            jenisLayanan = jenisLayanan;
            jarak = jarak;
            tanggalPesan = tanggalPesan;
        }

        public void CetakRiwayat()
        {
            Console.WriteLine($"1. {jenisLayanan} | {jarak} km | {tanggalPesan}");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            LayananMotor motor = new LayananMotor("nat", "ABC124", "stasiun", 6500, 10);
            motor.tampilInfo();

            RiwayatPerjalanan riwayat = new RiwayatPerjalanan(
                "motor", 10, "12-10-2025"
            );

            riwayat.CetakRiwayat();
        }
    }
}

