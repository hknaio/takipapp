using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace YatirimTakip.Helpers
{
    /// <summary>
    /// Yakalanan hataları kullanıcıya anlaşılır bir mesajla gösterir; teknik ayrıntı kullanıcıya gösterilmez,
    /// yalnızca yerel günlük dosyasına (%LocalAppData%\YatirimTakip\hata.log) yazılır.
    /// </summary>
    internal static class HataMesaji
    {
        private const long GunlukEnBuyukBoyut = 2 * 1024 * 1024;

        /// <param name="ex">Yakalanan hata.</param>
        /// <param name="islem">İsteğe bağlı kısa bağlam, örn. "Dosya indirilemedi".</param>
        public static void Goster(Exception ex, string? islem = null)
        {
            Gunlukle(ex, islem);

            string neden = NedenMetni(ex);
            string mesaj = string.IsNullOrWhiteSpace(islem) ? neden : $"{islem}.\n\n{neden}";

            try
            {
                MessageBox.Show(mesaj, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch
            {
                // mesaj kutusu gösterilemiyorsa yapılacak bir şey yok
            }
        }

        private static string NedenMetni(Exception ex)
        {
            for (Exception? e = ex; e != null; e = e.InnerException)
            {
                switch (e)
                {
                    case DbUpdateConcurrencyException:
                        return "Bu kayıt başka bir kullanıcı tarafından değiştirilmiş olabilir. Ekranı yenileyip işlemi tekrar deneyin.";

                    case SqlException sql:
                        return sql.Number switch
                        {
                            2627 or 2601 => "Aynı kayıt zaten mevcut. Girdiğiniz bilgileri kontrol edin.",
                            547 => "Bu kayıt başka kayıtlarla ilişkili olduğu için bu işlem yapılamıyor.",
                            515 => "Zorunlu alanlardan biri boş bırakılmış. Bilgileri kontrol edin.",
                            8152 or 2628 => "Girdiğiniz metin alanlardan biri için çok uzun. Bilgileri kontrol edin.",
                            1205 => "Veritabanı şu an yoğun. Lütfen birkaç saniye sonra tekrar deneyin.",
                            _ => "Veritabanı sunucusuna ulaşılamadı veya işlem tamamlanamadı. Ağ bağlantınızı kontrol edip tekrar deneyin."
                        };
                }
            }

            return ex switch
            {
                UnauthorizedAccessException => "Dosyaya erişim izniniz yok. Başka bir klasör seçmeyi deneyin.",
                IOException => "Dosya okunamadı veya yazılamadı. Dosya başka bir programda açıksa kapatıp tekrar deneyin.",
                FormatException or OverflowException => "Girilen değerlerden biri geçersiz. Sayı ve tarih alanlarını kontrol edin.",
                InvalidOperationException when ex.Message.Contains("transient", StringComparison.OrdinalIgnoreCase)
                    => "Veritabanı bağlantısında geçici bir kesinti oldu. Ağ bağlantınızı kontrol edip tekrar deneyin.",
                _ => "İşlem tamamlanamadı. Lütfen tekrar deneyin; sorun devam ederse sistem yöneticisine bildirin."
            };
        }

        private static void Gunlukle(Exception ex, string? islem)
        {
            try
            {
                string klasor = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "YatirimTakip");
                Directory.CreateDirectory(klasor);
                string dosya = Path.Combine(klasor, "hata.log");

                if (File.Exists(dosya) && new FileInfo(dosya).Length > GunlukEnBuyukBoyut)
                    File.Delete(dosya);

                File.AppendAllText(dosya,
                    $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {islem}{Environment.NewLine}{ex}{Environment.NewLine}{Environment.NewLine}");
            }
            catch
            {
                // günlük yazılamıyorsa sessizce devam edilir
            }
        }
    }
}
