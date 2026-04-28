using System.Text;
using System.Text.RegularExpressions;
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
        // 🔥 الجديد (ATS optimized)
        public static string ExtractCvText(Stream stream)
        {
            using var doc = PdfDocument.Open(stream);

            var sb = new StringBuilder();

            foreach (var page in doc.GetPages())
            {
                sb.AppendLine(page.Text);
            }

            var text = sb.ToString();

            // 🔥 تنظيف النص
            text = text.Replace("\n", " ")
                       .Replace("\r", " ")
                       .Trim();

            // 🔥 remove extra spaces
            text = Regex.Replace(text, @"\s+", " ");

            // 🔥 safety trim (important للـ AI)
            if (text.Length > 4000)
                text = text.Substring(0, 4000);

            return text;
        }
    
}
}
