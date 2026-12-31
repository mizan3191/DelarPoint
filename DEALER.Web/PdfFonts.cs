namespace DEALER.Web
{
    /// <summary>
    /// Font settings shared by every QuestPDF export.
    /// Nirmala UI ships with Windows and has full Bengali glyph coverage, so the
    /// exported PDF reports render Bangla text (headers, titles, data) correctly.
    /// If the font is not present on the machine, QuestPDF falls back to its
    /// built-in font without throwing.
    /// </summary>
    public static class PdfFonts
    {
        public const string Family = "Nirmala UI";
    }
}
