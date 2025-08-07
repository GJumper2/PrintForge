using PdfSharpCore.Drawing;
using PdfSharpCore.Pdf;
using SkiaSharp;
using System.IO;
using ZXing;
using ZXing.Common;
using ZXing.SkiaSharp;
using ZXing.SkiaSharp.Rendering;

namespace PrintForge.Utils
{
    public static class QRCodeGenerator
    {
        public static void ExportQRCodeToPDF(string content, string filePath)
        {
            double mm = 72.0 / 25.4;
            double pageWidth = 210 * mm; // A4
            double pageHeight = 297 * mm;

            var doc = new PdfDocument();
            var page = doc.AddPage();
            page.Width = pageWidth;
            page.Height = pageHeight;

            var gfx = XGraphics.FromPdfPage(page);

            var writer = new BarcodeWriter<SKBitmap>
            {
                Format = BarcodeFormat.QR_CODE,
                Options = new EncodingOptions
                {
                    Height = 200,
                    Width = 200,
                    Margin = 2
                },
                Renderer = new SKBitmapRenderer()
            };

            using (var img = writer.Write(content))
            using (var image = SKImage.FromBitmap(img))
            using (var data = image.Encode(SKEncodedImageFormat.Png, 100))
            using (var ms = new MemoryStream())
            {
                data.SaveTo(ms);
                var qrImage = XImage.FromStream(() => new MemoryStream(ms.ToArray()));
                gfx.DrawImage(qrImage, (pageWidth - 200) / 2, 100); // center
                gfx.DrawString(content, new XFont("Arial", 12), XBrushes.Black,
                    new XRect(0, 320, pageWidth, 30), XStringFormats.TopCenter);
            }

            doc.Save(filePath);
        }
    }
}
