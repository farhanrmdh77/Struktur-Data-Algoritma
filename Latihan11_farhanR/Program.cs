using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace Latihan11_farhanR
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string nm, kd, nt, nh, mb, np;
            int ht, jp, htb, ub, uk;

            Console.WriteLine("----- PROGRAM TIKET -----");
            Console.WriteLine("-------------------------");
            Console.Write(" NAMA PENUMPANG     : "); nm = Console.ReadLine();
            Console.Write(" No Handphone       : "); nh = Console.ReadLine();
            Console.WriteLine("-----------------------------------");
            Console.WriteLine("-- DAFTAR KODE TUJUAN -- ");
            Console.WriteLine();
            Console.Write("[1]. PADANG = PD\n[2]. JAMBI = JBI\n[3]. PEKANBARU = PK\n[4]. MEDAN = MD\n[5]. LAMPUNG = LP\n[6]. BENGKULU = BL\n[7]. PALEMBANG = PL\n");
            Console.WriteLine();
            Console.Write(" KODE TUJUAN        : "); kd = Console.ReadLine();
            Console.WriteLine("-----------------------------------------------------");
            Console.WriteLine();

            if (kd == "PD")
            {
                nt = "PADANG";
                ht = 200000;
                mb = "Supra";
                np = "BH 1890 KM";
            }
            else if (kd == "JBI")
            {
                nt = "JAMBI";
                ht = 230000;
                mb = "Brio";
                np = "BH 7019 MU";
            }
            else if (kd == "PL")
            {
                nt = "PALEMBANG";
                ht = 150000;
                mb = "Pajero";
                np = "BH 9087 BJ";
            }
            else if (kd == "PK")
            {
                nt = "PEKANBARU";
                ht = 250000;
                mb = "Bugatti";
                np = "BH 2019 MU";
            }
            else if (kd == "MD")
            {
                nt = "MEDAN";
                ht = 300000;
                mb = "Kijang";
                np = "BH 1980 KU";
            }
            else if (kd == "LP")
            {
                nt = "LAMPUNG";
                ht = 250000;
                mb = "Innova";
                np = "B 8900 JK";
            }
            else if (kd == "BL")
            {
                nt = "BENGKULU";
                ht = 400000;
                mb = "Lamborgini";
                np = "B 4065 CR";
            }
            else
            {
                nt = "TIDAK ADA";
                ht = 0;
                mb = "TIDAK ADA";
                np = "TIDAK ADA";
            }

            Console.WriteLine(" Tujuan Anda Adalah       : " + nt);
            Console.WriteLine(" Harga Tiket Anda Adalah  : " + ht);
            Console.WriteLine("-----------------------------------------------------");
            Console.WriteLine();
            Console.Write(" SILAHKAN MASUKKAN JUMLAH PENUMPANG : ");
            jp = int.Parse(Console.ReadLine());

            Console.WriteLine();

            htb = jp * ht;
            Console.WriteLine(" Jumlah Penumpang Anda " + jp + " Orang ");
            Console.WriteLine(" JUMLAH PEMBAYARAN ANDA ADALAH Rp. " + htb + " Rupiah");
            Console.WriteLine();
            Console.WriteLine("-----------------------------------------------------");
            Console.WriteLine();
            Console.Write(" JUMLAH UANG YANG DIBAYARKAN : ");
            ub = int.Parse(Console.ReadLine());

            uk = ub - htb;

            Console.WriteLine();
            Console.WriteLine("----------------------------------------------------------");
            Console.WriteLine("---------------DATA KEBERANGKATAN PENUMPANG---------------");
            Console.WriteLine("----------------------------------------------------------");
            Console.WriteLine("Hallo " + nm + " || Nomor Handphone: " + nh);
            Console.WriteLine("Tujuan Keberangkatan Anda adalah " + nt + " dengan jumlah penumpang " + jp + " orang");
            Console.WriteLine("Kendaraan yang akan digunakan adalah " + mb + " dengan no plat " + np);
            Console.WriteLine();
            Console.WriteLine("TOTAL PEMBAYARAN TIKET        : Rp. " + htb);
            Console.WriteLine("TOTAL UANG YANG ANDA BAYARKAN : Rp. " + ub);
            Console.WriteLine("UANG KEMBALIAN ANDA ADALAH    : Rp. " + uk);
            Console.WriteLine();
            Console.WriteLine("TERIMA KASIH, SEMOGA PERJALANAN ANDA MENYENANGKAN");
            Console.WriteLine();


            Console.Write(" UANG KEMBALIAN ANDA ADALAH Rp. " + uk + " Rupiah ");

            Console.ReadKey();
        }
    }
}
