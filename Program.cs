using System;
using System.Globalization;
using TP_MODUL9_103022400048;

namespace TP_MODUL9_103022400048
{
    class Program
    {
        static void Main(string[] args)
        {
            CovidConfig config = new CovidConfig();
            config.PrintConfig();

            Console.Write($"Berapa suhu badan anda saat ini? Dalam nilai <{config.SatuanSuhu.ToUpper()}> : ");
            string inputSuhuStr = Console.ReadLine();

            if (!double.TryParse(inputSuhuStr, NumberStyles.Any,
                CultureInfo.InvariantCulture, out double inputSuhu))
            {
                Console.WriteLine("Input suhu tidak valid.");
                return;
            }

            Console.Write("Berapa hari yang lalu (perkiraan) anda terakhir memiliki gejala deman? : ");
            string inputHariStr = Console.ReadLine();

            if (!double.TryParse(inputHariStr, NumberStyles.Any,
                CultureInfo.InvariantCulture, out double inputHari))
            {
                Console.WriteLine("Input hari tidak valid.");
                return;
            }

            bool suhuNormal = false;
            string satuan = config.SatuanSuhu.ToLower();

            if (satuan == "celcius")
                suhuNormal = inputSuhu >= 36.5 && inputSuhu <= 37.5;
            else if (satuan == "fahrenheit")
                suhuNormal = inputSuhu >= 97.7 && inputSuhu <= 99.5;

            bool hariAman = inputHari < config.BatasHariDeman;

            Console.WriteLine();
            if (suhuNormal && hariAman)
            {
                Console.WriteLine("HASIL: " + config.PesanDiterima);
            }
            else
            {
                Console.WriteLine("HASIL: " + config.PesanDitolak);
                if (!suhuNormal)
                    Console.WriteLine($"  Suhu {inputSuhu} {satuan} di luar batas normal.");
                if (!hariAman)
                    Console.WriteLine($"  Hari deman {inputHari} melebihi batas {config.BatasHariDeman} hari.");
            }

            Console.WriteLine();
            config.UbahSatuan();
            config.PrintConfig();
        }
    }
}
