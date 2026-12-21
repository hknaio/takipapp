namespace YatirimTakip.Helpers
{
    /// <summary>"Excele Aktar" düğmesini, Getir düğmesinin bordo temasıyla uyumlu koyu yeşil renge getirir.</summary>
    internal static class ExcelButonu
    {
        private static readonly Color Yesil = ColorTranslator.FromHtml("#2E6B4A");
        private static readonly Color YesilKoyu = ColorTranslator.FromHtml("#22543A");

        public static void Stil(Button btn)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.BackColor = Yesil;
            btn.ForeColor = Color.White;
            btn.Font = new Font(btn.Font, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;
            btn.FlatAppearance.MouseOverBackColor = YesilKoyu;
            btn.FlatAppearance.MouseDownBackColor = YesilKoyu;
        }
    }
}
