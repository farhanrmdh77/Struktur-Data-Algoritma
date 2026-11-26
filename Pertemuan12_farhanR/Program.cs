using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pertemuan12_farhanR
{
    internal class Program
    {
        static void persegipanjang()
        {
            int p, l, L;
            Console.WriteLine(" MENCARI LUAS PERSEGI PANJANG ");
            Console.WriteLine();
            Console.Write(" masukkan nilai panjang : "); p = int.Parse(Console.ReadLine());
            Console.Write(" masukkan nilai lebar   : "); l = int.Parse(Console.ReadLine());

            L = p * l;

            Console.WriteLine();
            Console.Write(" Luas Persegi Panjang Adalah " + L + " cm ");
        }


        static void segitiga()
        {
            int a, t, Ls;
            Console.WriteLine(" MENCARI LUAS SEGITIGA ");
            Console.WriteLine();
            Console.Write(" masukkan nilai alas    : "); a = int.Parse(Console.ReadLine());
            Console.Write(" masukkan nilai tinggi  : "); t = int.Parse(Console.ReadLine());

            Ls = (a * t) /2;

            Console.WriteLine();
            Console.Write(" Luas Segitiga Adalah " + Ls + " cm ");
        }


        static void balok()
        {
            int p, l, t, V;
            Console.WriteLine(" MENCARI LUAS BALOK ");
            Console.WriteLine();
            Console.Write(" masukkan nilai panjang    : "); p = int.Parse(Console.ReadLine());
            Console.Write(" masukkan nilai lebar      : "); l = int.Parse(Console.ReadLine());
            Console.Write(" masukkan nilai tinggi     : "); t = int.Parse(Console.ReadLine());

            V = p * l * t;

            Console.WriteLine();
            Console.Write(" Luas Balok Adalah " + V + " cm ");
        }


        static void kubus()
        {
            int s,V;
            Console.WriteLine(" MENCARI VOLUME KUBUS ");
            Console.WriteLine();
            Console.Write(" masukkan nilai sisi     : "); s = int.Parse(Console.ReadLine());
            Console.Write(" masukkan nilai sisi     : "); s = int.Parse(Console.ReadLine());
            Console.Write(" masukkan nilai sisi     : "); s = int.Parse(Console.ReadLine());

            V = s * s * s;

            Console.WriteLine();
            Console.Write(" Volume Kubus Adalah " + V + " cm3 ");
        }


        static void trapesium()
        {
            int La, tp, V;
            Console.WriteLine(" MENCARI VOLUME TRAPESIUM ");
            Console.WriteLine();
            Console.Write(" masukkan nilai luas alas          : "); La = int.Parse(Console.ReadLine());
            Console.Write(" masukkan nilai tinggi prisma      : "); tp = int.Parse(Console.ReadLine());
           
            V = La * tp;

            Console.WriteLine();
            Console.Write(" Volume Trapesium Adalah " + V + " cm3 ");
        }


        static void jajargenjang()
        {
            int L, h, V;
            Console.WriteLine(" MENCARI VOLUME JAJAR GENJANG  ");
            Console.WriteLine();
            Console.Write(" masukkan nilai luas alas    : "); L = int.Parse(Console.ReadLine());
            Console.Write(" masukkan nilai tinggi       : "); h = int.Parse(Console.ReadLine());

            V = L * h;

            Console.WriteLine();
            Console.Write(" Volume Jajar Genjang Adalah " + V + " cm3 ");
        }

        static void Main(string[] args)
        {
            int pilihan;
            string pilih;

        atas:
            Console.Write("[1]. Persegi Panjang\n[2]. Segitiga\n[3]. Balok\n[4]. Kubus\n[5]. Trapesium\n[6]. Jajar Genjang\n" + "[7]. Bersihkan Layar\n\nMasukkan Pilihan Anda: ");
            pilihan = int.Parse(Console.ReadLine());
            Console.WriteLine();

            if (pilihan == 1)
            {
                persegipanjang();
            }
            else if (pilihan == 2)
            {
                segitiga();
            }
            else if (pilihan == 3)
            {
                balok();
            }
            else if (pilihan == 4)
            {
                kubus();
            }
            else if (pilihan == 5)
            {
                trapesium();
            }
            else if (pilihan == 6)
            {
                jajargenjang();
            }
            else if (pilihan == 7)
            {
                Console.Clear();
                goto atas;
            }
            else
            {
                Console.WriteLine("Pilihan tidak valid. Silahkan coba lagi.");
            }

            Console.WriteLine();
            Console.WriteLine();
            Console.Write("APAKAH INGIN LANJUT MENCARI LUAS BANGUN YANG LAIN\nMasukkan Pilihan Anda Yes/No  :  ");
            pilih = Console.ReadLine();
            if (pilih == "Yes")
            {
                goto atas;
            }
            else if (pilih == "No")
            {
                Console.Clear();
                goto atas;
            }
            else
            {
                Console.Write(" tidak ada pilihan");
            }



        }
    }
}
