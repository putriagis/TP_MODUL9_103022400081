using System;
using System.Collections.Generic;
using System.Text;
using System.IO;
using Newtonsoft.Json;

namespace TP_MODUL9_103022400081
{
    public class CovidConfig
    {
        public string satuan_suhu;
        public int batas_hari_deman;
        public string pesan_ditolak;
        public string pesan_diterima;

        public CovidConfig()
        {
            LoadConfig();
        }

        public void LoadConfig()
        {
            string path = "covid_config.json";

            if (File.Exists(path))
            {
                string json = File.ReadAllText(path);
                var data = JsonConvert.DeserializeObject<CovidConfigData>(json);

                if (data != null)
                {
                    satuan_suhu = data.satuan_suhu;
                    batas_hari_deman = data.batas_hari_deman;
                    pesan_ditolak = data.pesan_ditolak;
                    pesan_diterima = data.pesan_diterima;
                }
            }
            else
            {
                satuan_suhu = "celcius";
                batas_hari_deman = 14;
                pesan_ditolak = "Anda tidak diperbolehkan masuk ke dalam gedung ini";
                pesan_diterima = "Anda dipersilahkan untuk masuk ke dalam gedung ini";
            }
        }

        public void UbahSatuan()
        {
            if (satuan_suhu == "celcius")
                satuan_suhu = "fahrenheit";
            else
                satuan_suhu = "celcius";
        }
    }
    class CovidConfigData
    {
        public string satuan_suhu { get; set; }
        public int batas_hari_deman { get; set; }
        public string pesan_ditolak { get; set; }
        public string pesan_diterima { get; set; }
    }
}