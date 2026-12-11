using System.Drawing;
using WinFormsApp1.Models;

namespace YatirimTakip.Helpers
{
    /// <summary>
    /// Proje listelerinde Kesin Kabul Tarihi'ne göre satır rengi:
    /// tarihi geçmiş ve durumu "Sonuçlandı" olmayan kayıtlar kırmızı,
    /// tarihine 30 gün veya daha az kalan (ve sonuçlanmamış) kayıtlar turuncu.
    /// Renk yalnızca ilgili satırın hücresine uygulanır; sütunun genel stili değiştirilmez.
    /// </summary>
    internal static class KesinKabulRenk
    {
        public const int UyariGunu = 30;

        public static void Uygula(DataGridView grid, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= grid.Rows.Count)
                return;

            if (grid.Rows[e.RowIndex].DataBoundItem is not Proje proje
                || proje.KesinKabulTarihi is not DateTime tarih
                || proje.ProjeDurumu == ProjeDurumu.Sonuclandi)
                return;

            double kalanGun = (tarih.Date - DateTime.Today).TotalDays;

            if (kalanGun < 0)
            {
                e.CellStyle.BackColor = Color.Red;
                e.CellStyle.ForeColor = Color.White;
                e.CellStyle.SelectionBackColor = Color.Red; // seçili hücre satırdan farklı renge dönmesin
                e.CellStyle.SelectionForeColor = Color.White; // seçili hücrede de okunur kalsın
            }
            else if (kalanGun <= UyariGunu)
            {
                e.CellStyle.BackColor = Color.Orange;
                e.CellStyle.ForeColor = Color.Black;
                e.CellStyle.SelectionBackColor = Color.Orange;
                e.CellStyle.SelectionForeColor = Color.Black;
            }
        }
    }
}
