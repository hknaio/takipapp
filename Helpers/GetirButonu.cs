namespace YatirimTakip.Helpers
{
    /// <summary>
    /// Filtre alanlarındaki "Getir" düğmesini uygulamanın bordo temasına uygun, daha anlaşılır hale getirir:
    /// bordo zemin, beyaz kalın yazı, imleç değişimi, üzerine gelince renk değişimi
    /// ve filtre kutularında Enter tuşuyla listeyi getirme.
    /// </summary>
    internal static class GetirButonu
    {
        private static readonly Color Bordo = ColorTranslator.FromHtml("#7A1F2E");
        private static readonly Color BordoKoyu = ColorTranslator.FromHtml("#5E1722");

        /// <summary>Yalnızca görünümü ve imleci düzenler; boyut ve konuma dokunmaz.</summary>
        public static void Stil(Button btn)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.BackColor = Bordo;
            btn.ForeColor = Color.White;
            btn.Font = new Font(btn.Font, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;
            btn.FlatAppearance.MouseOverBackColor = BordoKoyu;
            btn.FlatAppearance.MouseDownBackColor = BordoKoyu;
        }

        public static void Uygula(Button btn, params ComboBox[] filtreKutulari)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.BackColor = Bordo;
            btn.ForeColor = Color.White;
            btn.Font = new Font(btn.Font, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;
            btn.Size = new Size(130, 33);               // yanındaki filtre kutularıyla aynı yükseklik
            btn.Top = filtreKutulari.Length > 0 ? filtreKutulari[0].Top : btn.Top;
            btn.FlatAppearance.MouseOverBackColor = BordoKoyu;
            btn.FlatAppearance.MouseDownBackColor = BordoKoyu;

            foreach (var kutu in filtreKutulari)
            {
                kutu.KeyDown += (s, e) =>
                {
                    if (e.KeyCode == Keys.Enter)
                    {
                        e.Handled = true;
                        e.SuppressKeyPress = true;
                        btn.PerformClick();
                    }
                };
            }
        }
    }
}
