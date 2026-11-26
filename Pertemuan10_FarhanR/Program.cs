using System;
using System.Collections.Generic;
using System.Linq;
using System.Security;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Pertemuan10_FarhanR
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int gp, tj, pot, kop, ttlgj;
            string nm, kd, nj;
            

            Console.WriteLine("Program Gaji Karyawan");
            Console.WriteLine("---------------------");
            Console.WriteLine();
            Console.Write("Nama Karyawan : "); nm = Console.ReadLine();
            Console.Write("Kode Jabatan : "); kd = Console.ReadLine();
            Console.WriteLine();
            if (kd == "MG")
            {
                nj = "Manager";
                gp = 4000000;
                tj = 2000000;
                pot = 500000;
                kop = 150000;
            }
            else if (kd == "KB")
            {
                nj = "Kepala Bagian";
                gp = 3500000;
                tj = 1500000;
                pot = 300000;
                kop = 150000;
            }
            else if (kd == "SB")
            {
                nj = "Staff Bagian";
                gp = 3000000;
                tj = 1300000;
                pot = 300000;
                kop = 150000;
            }
            else if (kd == "OB")
            {
                nj = "Office Boy";
                gp = 1800000;
                tj = 500000;
                pot = 100000;
                kop = 150000;
            }
            else if (kd == "MRKT")
            {
                nj = "Marketing";
                gp = 2500000;
                tj = 1200000;
                pot = 200000;
                kop = 150000;
            }
            else if (kd == "SALES")
            {
                nj = "Sales";
                gp = 2700000;
                tj = 1000000;
                pot = 200000;
                kop = 150000;
            }
            else
            {
                nj = "Tidak Ada";
                gp = 0;
                tj = 0;
                pot = 0;
                kop = 0;
            }
            Console.WriteLine();
            Console.WriteLine("Hallo " + nm+"," + " Jabatan " + nj); 
            Console.WriteLine("Berikut Rekapan Gaji Bulan Ini : ");

            Console.WriteLine();
            Console.WriteLine("Nama Jabatan : " + nj);
            Console.WriteLine("Gaji Pokok : " + gp);
            Console.WriteLine("Tunjangan : " + tj);
            Console.WriteLine("Koperasi : " + kop);
            Console.WriteLine("Potongan : " + pot);

            ttlgj = gp + tj - kop - pot;

            Console.WriteLine();
            Console.WriteLine("Total Gaji Bersih kamu Bulan ini sebesar = Rp." + ttlgj + ",00");

            Console.ReadKey();

        }
    }
}
