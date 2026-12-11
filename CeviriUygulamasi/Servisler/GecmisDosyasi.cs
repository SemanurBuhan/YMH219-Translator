using System.Collections.Generic;
using System.IO;
using System.Text.Encodings.Web;
using System.Text.Json;
using CeviriUygulamasi.Modeller;

namespace CeviriUygulamasi.Servisler
{
    public static class GecmisDosyasi
    {
        private static readonly JsonSerializerOptions Ayarlar = new JsonSerializerOptions
        {
            WriteIndented = true,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        };

        public static List<GecmisKaydi> Oku(string yol)
        {
            if (!File.Exists(yol))
            {
                return new List<GecmisKaydi>();
            }

            try
            {
                return JsonSerializer.Deserialize<List<GecmisKaydi>>(File.ReadAllText(yol)) ?? new List<GecmisKaydi>();
            }
            catch (JsonException ex)
            {
                throw new InvalidDataException("Geçmiş dosyası okunamadı.", ex);
            }
        }

        public static void Yaz(string yol, IEnumerable<GecmisKaydi> kayitlar)
        {
            string klasor = Path.GetDirectoryName(yol);
            if (!string.IsNullOrEmpty(klasor))
            {
                Directory.CreateDirectory(klasor);
            }
            File.WriteAllText(yol, JsonSerializer.Serialize(kayitlar, Ayarlar));
        }
    }
}
