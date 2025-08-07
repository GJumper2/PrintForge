using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Media;
using System.Windows;
using System.Windows.Interop;

namespace PrintForge.Utils
{
    using System;
    using System.IO;
    using System.Runtime.InteropServices;
    using System.Windows.Media;

    namespace PrintForge.Utils
    {
        public static class FontLoader
        {
            [DllImport("gdi32.dll", SetLastError = true)]
            private static extern IntPtr AddFontResourceEx(string lpszFilename, uint fl, IntPtr pdv);

            private const uint FR_PRIVATE = 0x10;

            public static FontFamily LoadFontFromFile(string fontFilePath, out string fontName)
            {
                fontName = null;

                if (!File.Exists(fontFilePath))
                    throw new FileNotFoundException("Font file not found", fontFilePath);

                AddFontResourceEx(fontFilePath, FR_PRIVATE, IntPtr.Zero);

                // Use a pack URI for WPF to resolve the font family from the file path
                Uri fontUri = new Uri(fontFilePath, UriKind.Absolute);

                var fontFamily = new FontFamily(fontUri, "./#Custom Font");
                fontName = fontFamily.Source;

                return fontFamily;
            }
        }
    }

}
