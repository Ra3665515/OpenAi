using UglyToad.PdfPig;

namespace WebApplication1.Services
{
    public class FileHelper
    {
        public static string ExtractText(Stream stream)
        {
            using var doc = PdfDocument.Open(stream);
            var text = "";

            foreach (var page in doc.GetPages())
            {
                text += page.Text;
            }

            return text;
        }
    }
}
