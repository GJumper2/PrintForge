using PdfSharpCore.Pdf;
using PdfSharpCore.Drawing;

namespace PrintForge.Utils
{
    public static class GenerateStickers
    {
        public static void GeneratePDF(
            string path,
            string company,
            string price,
            string voucherType,
            int startNum,
            int pagesPerBook,
            int numBooks,
            double widthMm,
            double heightMm,
            double marginMm,
            double pageWidth,
            double pageHeight,
            XFont headerFont,
            XFont subFont,
            XFont rangeFont)
        {
            PdfDocument doc = new PdfDocument();
            PdfPage page = doc.AddPage();
            page.Width = pageWidth;
            page.Height = pageHeight;

            XGraphics gfx = XGraphics.FromPdfPage(page);

            double mm = 72.0 / 25.4; // mm to points
            double stickerWidth = widthMm * mm;
            double stickerHeight = heightMm * mm;
            double margin = marginMm * mm;

            int stickersPerRow = (int)(pageWidth / stickerWidth);
            int stickersPerCol = (int)(pageHeight / stickerHeight);
            int stickersPerPage = stickersPerRow * stickersPerCol;

            int currentSticker = 0;
            int startVal = startNum;
            int col = 0, row = 0;



            for (int i = 0; i < numBooks; i++)
            {
                int endVal = startVal + pagesPerBook - 1;

                // Calculate position
                double x = margin + col * stickerWidth;
                double y = margin + row * stickerHeight;

                // Draw sticker
                double lineSpacing = 2; // optional spacing between lines
                double yOffset = y;

                double headerHeight = headerFont.Size;
                gfx.DrawString(company, headerFont, XBrushes.Black, new XRect(x, yOffset, stickerWidth, headerHeight), XStringFormats.TopCenter);
                yOffset += headerHeight + lineSpacing;

                double subHeight = subFont.Size;
                gfx.DrawString("N$ " + price + "    " + voucherType, subFont, XBrushes.Black, new XRect(x, yOffset, stickerWidth, subHeight), XStringFormats.TopCenter);
                yOffset += subHeight + lineSpacing;

                double rangeHeight = rangeFont.Size;
                gfx.DrawString($"{startVal:D7} - {endVal:D7}", rangeFont, XBrushes.Black, new XRect(x, yOffset, stickerWidth, rangeHeight), XStringFormats.TopCenter);


                currentSticker++;
                col++;
                if (col >= stickersPerRow)
                {
                    col = 0;
                    row++;
                }

                if (currentSticker % stickersPerPage == 0 && i < numBooks - 1)
                {
                    page = doc.AddPage();
                    page.Width = pageWidth;
                    page.Height = pageHeight;
                    gfx = XGraphics.FromPdfPage(page);
                    col = 0;
                    row = 0;
                }

                startVal = endVal + 1;
            }

            doc.Save(path);
            doc.Close();
        }

    }
}
