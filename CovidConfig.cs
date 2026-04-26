using System;
using System.IO;
using System.Text.Json;

namespace TP_MODUL9_103022400048
{
    public class CovidConfig
    {
        private string _satuanSuhu = "celcius";
        private double _batasHariDeman = 14;
        private string _pesanDitolak = "Anda tidak diperbolehkan masuk ke dalam gedung ini";
        private string _pesanDiterima = "Anda dipersilahkan untuk masuk ke dalam gedung ini";

        public string SatuanSuhu { get { return _satuanSuhu; } }
        public double BatasHariDeman { get { return _batasHariDeman; } }
        public string PesanDitolak { get { return _pesanDitolak; } }
        public string PesanDiterima { get { return _pesanDiterima; } }

        public CovidConfig()
        {
            LoadConfig();
        }

        private void LoadConfig()
        {
            string configPath = "covid_config.json";

            if (!File.Exists(configPath))
            {
                Console.WriteLine("File konfigurasi tidak ditemukan. Menggunakan nilai default.");
                return;
            }

            try
            {
                string jsonString = File.ReadAllText(configPath);
                JsonDocument doc = JsonDocument.Parse(jsonString);
                JsonElement root = doc.RootElement;

                if (root.TryGetProperty("satuan_suhu", out JsonElement satuanEl))
                {
                    string val = satuanEl.GetString();
                    if (!string.IsNullOrEmpty(val))
                        _satuanSuhu = val;
                }

                if (root.TryGetProperty("batas_hari_deman", out JsonElement batasEl))
                {
                    string val = batasEl.GetString();
                    if (double.TryParse(val, out double parsed))
                        _batasHariDeman = parsed;
                }

                if (root.TryGetProperty("pesan_ditolak", out JsonElement ditolakEl))
                {
                    string val = ditolakEl.GetString();
                    if (!string.IsNullOrEmpty(val))
                        _pesanDitolak = val;
                }

                if (root.TryGetProperty("pesan_diterima", out JsonElement diterimaEl))
                {
                    string val = diterimaEl.GetString();
                    if (!string.IsNullOrEmpty(val))
                        _pesanDiterima = val;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error membaca konfigurasi: {ex.Message}. Menggunakan nilai default.");
            }
        }

        public void UbahSatuan()
        {
            if (_satuanSuhu.ToLower() == "celcius")
            {
                _satuanSuhu = "fahrenheit";
                Console.WriteLine("Satuan suhu diubah dari Celcius ke Fahrenheit.");
            }
            else
            {
                _satuanSuhu = "celcius";
                Console.WriteLine("Satuan suhu diubah dari Fahrenheit ke Celcius.");
            }
        }

        public void PrintConfig()
        {
            Console.WriteLine("Konfigurasi Saat Ini");
            Console.WriteLine($"Satuan Suhu     : {_satuanSuhu}");
            Console.WriteLine($"Batas Hari Deman: {_batasHariDeman}");
            Console.WriteLine($"Pesan Ditolak   : {_pesanDitolak}");
            Console.WriteLine($"Pesan Diterima  : {_pesanDiterima}");
            Console.WriteLine("\n");
        }
    }
}
