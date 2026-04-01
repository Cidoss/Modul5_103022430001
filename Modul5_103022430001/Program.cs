// See https://aka.ms/new-console-template for more information
using System;

namespace Modul5_103022430001
{
    public class PemrosesanData
    {
        public void DapatkanNilaiTerbesar<T>(T input1, T input2, T input3)
        {
            dynamic a = input1;
            dynamic b = input2;
            dynamic c = input3;

            if (a > b && a > c)
            {
                Console.WriteLine("Nilai Terbesar : " + a);
            }
            else if (b > a && b > c)
            {
                Console.WriteLine("Nilai Terbesar : " + b);
            }
            else if (c > b && c > a)
            {
                Console.WriteLine("Nilai Terbesar : " + c);
            }
        }
    }
    public class program
    {
        public static void Main(string[] args)
        {
            PemrosesanData data = new PemrosesanData();
            data.DapatkanNilaiTerbesar<float>(43.0f, 00.0f, 01.0f);
        }
    }
}
