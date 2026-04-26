using System;
using System.IO;
using System.Text.Json;

public class CovidConfigData
{
    public string satuan_suhu { get; set; }
    public int batas_hari_demam { get; set; }
    public string pesan_ditolak { get; set; }
    public string pesan_diterima { get; set; }
}

public class CovidConfig
{
    public string satuan_suhu { get; set; }
    public int batas_hari_demam { get; set; }
    public string pesan_ditolak { get; set; }
    public string pesan_diterima { get; set; }

    private const string filePath = "covid_config.json";

    public CovidConfig()
    {
        LoadConfig();
    }

    public void LoadConfig()
    {
        if (File.Exists(filePath))
        {
            string json = File.ReadAllText(filePath);
            CovidConfigData data = JsonSerializer.Deserialize<CovidConfigData>(json);

            if (data != null)
            {
                satuan_suhu = data.satuan_suhu;
                batas_hari_demam = data.batas_hari_demam;
                pesan_ditolak = data.pesan_ditolak;
                pesan_diterima = data.pesan_diterima;
            }
        }
        else
        {
            satuan_suhu = "celcius";
            batas_hari_demam = 14;
            pesan_ditolak = "Anda tidak diperbolehkan masuk ke dalam gedung ini";
            pesan_diterima = "Anda dipersilahkan untuk masuk ke dalam gedung ini";

            SaveConfig();
        }
    }

    public void SaveConfig()
    {
        var data = new CovidConfigData
        {
            satuan_suhu = satuan_suhu,
            batas_hari_demam = batas_hari_demam,
            pesan_ditolak = pesan_ditolak,
            pesan_diterima = pesan_diterima
        };

        var options = new JsonSerializerOptions { WriteIndented = true };
        string json = JsonSerializer.Serialize(data, options);
        File.WriteAllText(filePath, json);
    }

    public void UbahSatuan()
    {
        if (satuan_suhu.ToLower() == "celcius")
            satuan_suhu = "fahrenheit";
        else
            satuan_suhu = "celcius";

        SaveConfig();
    }
}