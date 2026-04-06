using PdfSharpCore.Fonts;

namespace MauiApp1.Services
{
    public class MauiFontResolver : IFontResolver
    {
        public string DefaultFontName => "Arial";

        public byte[] GetFont(string faceName)
        {
            // Windows system font use karo
            var fontPath = Path.Combine(
                Environment.GetFolderPath(
                    Environment.SpecialFolder.Fonts),
                "arial.ttf");

            if (File.Exists(fontPath))
                return File.ReadAllBytes(fontPath);

            // Android font path
            fontPath = "/system/fonts/Roboto-Regular.ttf";
            if (File.Exists(fontPath))
                return File.ReadAllBytes(fontPath);

            return Array.Empty<byte>();
        }

        public FontResolverInfo ResolveTypeface(
            string familyName, bool bold, bool italic)
        {
            return new FontResolverInfo(DefaultFontName);
        }
    }
}