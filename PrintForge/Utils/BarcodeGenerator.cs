using PdfSharpCore.Drawing;
using PdfSharpCore.Pdf;
using SkiaSharp;
using System.IO;
using ZXing;
using ZXing.Common;
using ZXing.Rendering;
using ZXing.SkiaSharp;
using ZXing.SkiaSharp.Rendering;


namespace PrintForge.Utils
{
    public static class BarcodeGenerator
    {
        public static void ExportBarcodesToPDF(string[] contents, string barcodeType, string filePath)
        {
            double mm = 72.0 / 25.4;
            double pageWidth = 210 * mm; // A4
            double pageHeight = 297 * mm;

            var doc = new PdfDocument();


            var writer = new BarcodeWriter<SKBitmap>
            {
                Format = BarcodeFormat.CODE_128, // Default (will override below)
                Options = new EncodingOptions
                {
                    Height = 100,
                    Width = 300,
                    Margin = 5
                },
                Renderer = new SKBitmapRenderer() // ✅ This is the correct renderer
            };


            switch (barcodeType)
            {
                case "Code 128":
                    writer.Format = BarcodeFormat.CODE_128;
                    break;
                case "EAN-13":
                    writer.Format = BarcodeFormat.EAN_13;
                    break;
                case "QR Code":
                    writer.Format = BarcodeFormat.QR_CODE;
                    writer.Options.Width = 150;
                    writer.Options.Height = 150;
                    break;
                default:
                    writer.Format = BarcodeFormat.CODE_128;
                    break;
            }

            int count = 0;
            PdfPage page = null;
            XGraphics gfx = null;
            double x = 20;
            double y = 30;



            foreach (string content in contents)
            {
                if (count % 6 == 0)
                {
                    page = doc.AddPage();
                    page.Width = pageWidth;
                    page.Height = pageHeight;
                    gfx = XGraphics.FromPdfPage(page);
                    x = 20;
                    y = 30;
                }

                using (var img = writer.Write(content))
                using (var image = SKImage.FromBitmap(img))
                using (var data = image.Encode(SKEncodedImageFormat.Png, 100))
                using (var ms = new MemoryStream())


                
                {
                    data.SaveTo(ms);
                    var barImage = XImage.FromStream(() => new MemoryStream(ms.ToArray()));
                    gfx.DrawImage(barImage, x, y);
                    gfx.DrawString(content, new XFont("Arial", 10), XBrushes.Black, new XRect(x, y + img.Height + 5, 300, 20), XStringFormats.TopLeft);
                    y += img.Height + 40;
                }

                count++;
            }

            doc.Save(filePath);
        }
    }
}
