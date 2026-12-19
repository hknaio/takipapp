using Microsoft.EntityFrameworkCore;
using WinFormsApp1.Data;

namespace YatirimTakip.Helpers
{
    /// <summary>Yol şubesi raporlarında (Faaliyet, Bütçe Takip) ortak kullanılan yardımcılar.</summary>
    internal static class YolRapor
    {
        public const string Mudurluk = "Yol ve Ulaşım Hizmetleri";

        /// <summary>
        /// Raporda çıkacak imalat sütunlarını sıralar: önce imalat tanımındaki sıraya (ID) göre,
        /// tanımda bulunmayan adlar (ör. eski/değişmiş adlar) en sona alfabetik gelir.
        /// </summary>
        public static List<string> SutunlariSirala(AppDbContext db, IEnumerable<string> imalatAdlari)
        {
            var sira = db.Imalats.AsNoTracking()
                .Where(i => i.Mudurluk == Mudurluk)
                .Select(i => new { i.Isim, i.ID })
                .ToList()
                .GroupBy(i => i.Isim)
                .ToDictionary(g => g.Key, g => g.Min(i => i.ID));

            return imalatAdlari
                .Where(a => !string.IsNullOrWhiteSpace(a))
                .Distinct()
                .OrderBy(a => sira.TryGetValue(a, out var id) ? id : int.MaxValue)
                .ThenBy(a => a)
                .ToList();
        }

        /// <summary>"Menfez (ad)" gibi, ölçü birimi eklenmiş başlık sözlüğü (imalat adı → birim).</summary>
        public static Dictionary<string, string> Birimler(AppDbContext db) =>
            db.Imalats.AsNoTracking()
                .Select(i => new { i.Isim, i.Birim })
                .ToList()
                .Where(i => !string.IsNullOrWhiteSpace(i.Birim))
                .GroupBy(i => i.Isim)
                .ToDictionary(g => g.Key, g => g.First().Birim.Trim());

        public static void Ekle<T>(Dictionary<T, double> sozluk, T anahtar, double deger) where T : notnull
        {
            sozluk[anahtar] = (sozluk.TryGetValue(anahtar, out var mevcut) ? mevcut : 0) + deger;
        }

        public static double Temiz(double deger) => double.IsNaN(deger) || double.IsInfinity(deger) ? 0 : deger;
    }
}
