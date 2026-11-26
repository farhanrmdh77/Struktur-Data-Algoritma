using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pertemuan13_FarhanR
{

    internal class Program
    {
        static ArrayList nama = new ArrayList();
        static ArrayList no_hp = new ArrayList();
        static ArrayList tujuan = new ArrayList();
        static ArrayList harga = new ArrayList();

        static void header()
        {
            Console.WriteLine("Program Arraylist Tiket");
            Console.WriteLine("=======================");
        }
        static void tambahData()
        {
            int jumlah;
            Console.WriteLine();
            Console.Write("Masukkan banyak data penumpang yang ingin diinputkan : ");
            jumlah = int.Parse(Console.ReadLine());

            for (int i = 0; i < jumlah; i++)
            {
                Console.WriteLine("--------------------");
                Console.WriteLine(" DATA KE " + (i + 1));
                Console.WriteLine("--------------------");
                Console.Write("Masukkan data nama: ");
                nama.Add(Console.ReadLine());
                Console.Write("Masukkan data No Hp: ");
                no_hp.Add(Console.ReadLine());
                Console.WriteLine("Masukkan data tujuan keberangkatan: ");
                tujuan.Add(Console.ReadLine());
                Console.WriteLine("Masukkan data harga: ");
                harga.Add(Console.ReadLine());
            }
        }
        static void Tampilkansemua()
        {
            if (nama.Count == 0)
            {
                Console.WriteLine("Belum ada data yang dimasukkan.");
                return;
            }

            for (int i = 0;i < nama.Count;i++)
            {
                Console.WriteLine();
                Console.WriteLine("============================");
                Console.WriteLine("DATA PENUMPANG KE " + (i + 1));
                Console.WriteLine("============================");
                Console.WriteLine("Nama                 : " + nama[i]);
                Console.WriteLine("No Hp                : " + no_hp[i]);
                Console.WriteLine("Tujuan keberangkatan : " + tujuan[i]);
                Console.WriteLine("harga tiket          : " + harga[i]);
                Console.WriteLine("============================"); 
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

                Console.WriteLine("1. Tambah data");
                Console.WriteLine("2. Tampilkan semua data");
                Console.WriteLine("3. Bersihkan layar");
                Console.WriteLine("4. Keluar");
                Console.WriteLine();
                Console.Write("Masukkan pilihan Anda: ");
                pilihan = int.Parse(Console.ReadLine());

                if (pilihan == 1)
                {
                    tambahData();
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
