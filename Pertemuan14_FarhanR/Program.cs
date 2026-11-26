using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pertemuan14_FarhanR
{
    internal class Program
    {
        static ArrayList namaPasien = new ArrayList();
        static ArrayList no_RekamMedis = new ArrayList();
        static ArrayList jenisKelamin = new ArrayList();
        static ArrayList tanggalJanjiTemu = new ArrayList();
        static ArrayList Diagnosis = new ArrayList();

        static ArrayList ID_Pasien = new ArrayList();
        static ArrayList tanggal_pendaftaran = new ArrayList();

        static void header()
        {
            Console.WriteLine("Program Pengobatan Klinik");
            Console.WriteLine("=========================");
        }
        static void tambahDataPasien()
        {
            int jumlah;
            Console.WriteLine();
            Console.Write("Masukkan Banyak Data Pasien Baru yang ingin Diperiksa: ");
            jumlah = int.Parse(Console.ReadLine());

            for (int i = 0; i < jumlah; i++)
            {
                Console.WriteLine("---------------------");
                Console.WriteLine(" DATA KE " + (i + 1));
                Console.WriteLine("---------------------");
                Console.Write(" Masukkan data nama pasien         : ");
                namaPasien.Add(Console.ReadLine());
                Console.Write(" Masukkan data no rekam medis      : ");
                no_RekamMedis.Add(Console.ReadLine());
                Console.Write(" Masukkan data jenis kelamin       : ");
                jenisKelamin.Add(Console.ReadLine());
                Console.Write(" Masukkan data tanggal janji temu  : ");
                tanggalJanjiTemu.Add(Console.ReadLine());
                Console.Write(" Masukkan data Diagnosis           : ");
                Diagnosis.Add(Console.ReadLine());
                Console.Write(" Masukkan data ID Pasien           : ");
                ID_Pasien.Add(Console.ReadLine());
                Console.Write(" Masukkan data tanggal pendaftaran : ");
                tanggal_pendaftaran.Add(Console.ReadLine());
            }
        }
        static void Tampilkansemua()
        {
            if (namaPasien.Count == 0)
            {
                Console.WriteLine("Belum ada data yang dimasukkan. ");
                return;
            }
            
            for (int i = 0;i < namaPasien.Count;i++)
            {
                Console.WriteLine();
                Console.WriteLine("=================================");
                Console.WriteLine("DATA PASIEN KE " + (i + 1));
                Console.WriteLine("=================================");
                Console.WriteLine("Nama Pasien                     : " + namaPasien[i]);
                Console.WriteLine("No Rekam Medis                  : " + no_RekamMedis[i]);
                Console.WriteLine("Jenis Kelamin                   : " + jenisKelamin[i]);
                Console.WriteLine("Tanggal Janji Temu              : " + tanggalJanjiTemu[i]);
                Console.WriteLine("Diagnosis                       : " + Diagnosis[i]);
                Console.WriteLine("ID Pasien                       : " + ID_Pasien.Count);
                Console.WriteLine("Tanggal Pendaftaran             : " + tanggal_pendaftaran[i]);
                Console.WriteLine("=================================");
            }
        }
        static void Main(string[] args)
        {

            header();

            int pilihan = 0;

            while (true)
            {
            Atas:
                Console.WriteLine("Pilihan :");

                Console.WriteLine();
                Console.WriteLine("1. Tambah data");
                Console.WriteLine("2. Tampilkan semua data");
                Console.WriteLine("3. Bersihkan layar");
                Console.WriteLine("4. Keluar");
                Console.WriteLine();
                Console.Write("Masukkan pilihan Anda: ");
                pilihan = int.Parse(Console.ReadLine());

                if (pilihan == 1)
                {
                    tambahDataPasien();
                }
                else if (pilihan == 2)
                {
                    Tampilkansemua();
                }
                else if (pilihan == 3)
                {
                    Console.Clear();
                    goto Atas;
                }
                else if (pilihan == 4)
                {
                    break;
                }
                else
                {
                    Console.WriteLine("Pilihan tidak valid.");
                }
                Console.WriteLine();
            }
        }
    }
}
