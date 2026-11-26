using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Latihan8_farhanrmdh
{
    internal class Program
    {
        static void Main(string[] args)
        {

            string vnik, vnm;
            int gp, tj, ti, ta, pot, gb;

            Console.WriteLine("Program Gaji Karyawan");
            Console.WriteLine("_____________________");
            Console.WriteLine();

            Console.Write("NIK                : "); vnik = Console.ReadLine();
            Console.Write("Nama Karyawan      : "); vnm = Console.ReadLine();
            Console.Write("Gaji Pokok         : "); gp = int.Parse(Console.ReadLine());
            Console.Write("Tunjangan Jabatan  : "); tj = int.Parse(Console.ReadLine());
            Console.Write("Tunjangan Istri    : "); ti = int.Parse(Console.ReadLine());
            Console.Write("Tunjangan Anak     : "); ta = int.Parse(Console.ReadLine());
            Console.Write("Potongan           : "); pot = int.Parse(Console.ReadLine());

            gb = gp + tj + ti + ta - pot;


            Console.WriteLine();
            Console.WriteLine("Gaji Bersih yang Anda Terima adalah sebesar = Rp " + gb + " Rupiah");

            Console.ReadKey();



        }
    }
}
