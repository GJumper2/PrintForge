using Microsoft.Win32;
using PdfSharpCore.Drawing;
using PdfSharpCore.Pdf;
using PrintForge.Utils;
using PrintForge.Utils;
using PrintForge.Utils.PrintForge.Utils;
using System;
using System.Diagnostics;
using System.IO;
using System.Reflection.Metadata;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using static System.Net.Mime.MediaTypeNames;

namespace PrintForge
{
    public partial class MainWindow : Window
    {
        //Public Variables
        double mmToPoints(double mm) => mm * 72.0 / 25.4;
        (double pageWidth, double pageHeight) GetPageSize()
        {
            string selectedSize = (cmbPageSize.SelectedItem as ComboBoxItem)?.Content?.ToString();
            switch (selectedSize)
            {
                case "A4":
                    return (mmToPoints(210), mmToPoints(297));
                case "Sticker Sheet 330x348":
                    return (mmToPoints(330), mmToPoints(348));
                case "Custom":
                    if (double.TryParse(txtCustomWidth.Text, out double customW) &&
                        double.TryParse(txtCustomHeight.Text, out double customH))
                    {
                        return (mmToPoints(customW), mmToPoints(customH));
                    }
                    else
                    {
                        MessageBox.Show("Invalid custom dimensions.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                        return (mmToPoints(210), mmToPoints(297)); // fallback A4
                    }
                default:
                    return (mmToPoints(210), mmToPoints(297));
            }
        }

        //Main Initialization
        public MainWindow()
        {
            InitializeComponent();
            LoadSystemFonts();
            var installedFonts = Fonts.SystemFontFamilies.Select(f => f.Source).ToList();
            txtCompany.FontFamily = new System.Windows.Media.FontFamily("Arial Black");


        }


        private XFontStyle ConvertToXFontStyle(FontWeight weight)
        {
            if (weight == FontWeights.Bold || weight == FontWeights.Black)
                return XFontStyle.Bold;
            return XFontStyle.Regular;
        }


        //Get Font Size
        private double GetSelectedFontSize(ComboBox sizeCombo)
        {
            string sizeText = (sizeCombo.SelectedItem as ComboBoxItem)?.Content?.ToString();
            return double.TryParse(sizeText, out double size) ? size : 12.0; // fallback default
        }


        private FontWeight GetSelectedFontWeight(ComboBox weightCombo)
        {
            string weight = (weightCombo.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "Normal";
            return weight switch
            {
                "Bold" => FontWeights.Bold,
                "Black" => FontWeights.Black,
                _ => FontWeights.Normal,
            };
        }


        //Call GenerateStickers on Btn_Click
        private void GenerateStickers_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string company = txtCompany.Text.Trim();
                string price = txtPrice.Text.Trim();
                string voucherType = txtBookType.Text.Trim();
                int startNum = int.Parse(txtStartNumber.Text);
                int pagesPerBook = int.Parse(txtPagesPerBook.Text);
                int numBooks = int.Parse(txtNumBooks.Text);
                double widthMm = double.Parse(txtWidth.Text);
                double heightMm = double.Parse(txtHeight.Text);
                double marginMm = double.Parse(txtMargin.Text);

                var (pageWidth, pageHeight) = GetPageSize();

                //Select Where to Save
                SaveFileDialog dialog = new SaveFileDialog
                {
                    Filter = "PDF file (*.pdf)|*.pdf",
                    Title = "Save Sticker PDF",
                    FileName = "stickers_output.pdf"
                };

                if (dialog.ShowDialog() == true)
                {
                    var headerFont = new XFont(
                        GetFontFamilyName(txtCompany.FontFamily),
                        GetSelectedFontSize(cmbFontCompanySize),
                        ConvertToXFontStyle(GetSelectedFontWeight(cmbFontCompWeight))
                    );

                    var subFont = new XFont(
                        GetFontFamilyName(txtPrice.FontFamily),
                        GetSelectedFontSize(cmbFontBookTypeSize),
                        ConvertToXFontStyle(GetSelectedFontWeight(cmbFontBookTypeWeight))
                    );

                    var rangeFont = new XFont(
                        GetFontFamilyName(txtStartNumber.FontFamily),
                        GetSelectedFontSize(cmbFontStartNumberSize),
                        ConvertToXFontStyle(GetSelectedFontWeight(cmbFontStartNumberWeight))
                    );



                    GenerateStickers.GeneratePDF(
                        dialog.FileName,
                        company,
                        price,
                        voucherType,
                        startNum,
                        pagesPerBook,
                        numBooks,
                        widthMm,
                        heightMm,
                        marginMm,
                        pageWidth,
                        pageHeight,
                        headerFont,
                        subFont,
                        rangeFont
                    );

                    MessageBox.Show("✅ Stickers PDF exported!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("❌ Error generating stickers: " + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }


        //Custom Size Popup
        private void cmbPageSize_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var selected = (cmbPageSize.SelectedItem as ComboBoxItem)?.Content?.ToString();

            if (customSizePanel == null) return; // Defer logic if not yet initialized

            customSizePanel.Visibility = selected == "Custom"
                ? Visibility.Visible
                : Visibility.Collapsed;
        }


        //Preview Stickers
        private void PreviewStickers_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                PreviewCanvas.Children.Clear();

                string company = txtCompany.Text.Trim();
                string price = txtPrice.Text.Trim();
                string voucherType = txtBookType.Text.Trim();
                int startNumber = int.Parse(txtStartNumber.Text);
                int pagesPerBook = int.Parse(txtPagesPerBook.Text);
                int numBooks = int.Parse(txtNumBooks.Text);
                double widthMm = double.Parse(txtWidth.Text);
                double heightMm = double.Parse(txtHeight.Text);
                double marginMm = double.Parse(txtMargin.Text);

                var (pageWidthPts, pageHeightPts) = GetPageSize();




                double mm = 72.0 / 25.4;
                double stickerWidth = widthMm * mm;
                double stickerHeight = heightMm * mm;
                double margin = marginMm * mm;

                int stickersPerRow = (int)((pageWidthPts - margin * 2) / stickerWidth);
                int stickersPerCol = (int)((pageHeightPts - margin * 2) / stickerHeight);

                double x = margin;
                double y = margin;
                int current = startNumber;

                for (int i = 0; i < numBooks; i++)
                {
                    int end = current + pagesPerBook - 1;

                    Border sticker = new Border
                    {
                        Width = stickerWidth,
                        Height = stickerHeight,
                        BorderBrush = Brushes.Gray,
                        BorderThickness = new Thickness(1),
                        Background = Brushes.White,
                        Child = new StackPanel
                        {
                            Children =
                    {
                        new TextBlock {
                                Text = company,
                                FontFamily = txtCompany.FontFamily,
                                FontWeight = GetSelectedFontWeight(cmbFontCompWeight),
                                FontSize = GetSelectedFontSize(cmbFontCompanySize),
                                HorizontalAlignment = HorizontalAlignment.Center,
                                Foreground = Brushes.Black
                            },

                        new TextBlock {
                                Text = $"N$ {price}  {voucherType}",
                                FontFamily = FontFamily = txtPrice.FontFamily,
                                FontWeight = GetSelectedFontWeight(cmbFontBookTypeWeight),
                                FontSize = GetSelectedFontSize(cmbFontBookTypeSize),
                                HorizontalAlignment = HorizontalAlignment.Center,
                                Foreground = Brushes.Black
                            },

                        new TextBlock {
                                Text = $"{current:D7} - {end:D7}",
                                FontFamily = FontFamily = txtStartNumber.FontFamily,
                                FontWeight = GetSelectedFontWeight(cmbFontStartNumberWeight),
                                FontSize = GetSelectedFontSize(cmbFontStartNumberSize),
                                HorizontalAlignment = HorizontalAlignment.Center,
                                Foreground = Brushes.Black
                            },
                        /*
                        new TextBlock { Text = $"N$ {price}  {voucherType}", HorizontalAlignment = HorizontalAlignment.Center, Foreground = Brushes.Black, FontFamily = txtPrice.FontFamily, FontWeight = GetSelectedFontWeight(cmbFontBookTypeWeight)},
                        new TextBlock { Text = $"{current:D7} - {end:D7}", /*FontWeight = FontWeights.Bold, HorizontalAlignment = HorizontalAlignment.Center, Foreground = Brushes.Black, FontFamily = txtStartNumber.FontFamily,FontWeight = GetSelectedFontWeight(cmbFontStartNumberWeight)} */
                    }
                        }
                    };

                    Canvas.SetLeft(sticker, x);
                    Canvas.SetTop(sticker, y);
                    PreviewCanvas.Children.Add(sticker);

                    current = end + 1;

                    x += stickerWidth;
                    if (x + stickerWidth > pageWidthPts)
                    {
                        x = margin;
                        y += stickerHeight;
                    }
                }

                PreviewCanvas.Width = pageWidthPts;
                PreviewCanvas.Height = y + stickerHeight + margin;
            }
            catch (Exception ex)
            {
                MessageBox.Show("⚠️ Preview error: " + ex.Message);
            }
        }
        private void PreviewCanvas_Loaded(object sender, RoutedEventArgs e)
        {
            // Grab the transform instance from the canvas
            previewScaleTransform = PreviewCanvas.LayoutTransform as ScaleTransform;
        }


        //Preview Stickers Logic
        private void zoomSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (previewScaleTransform != null)
            {
                previewScaleTransform.ScaleX = e.NewValue;
                previewScaleTransform.ScaleY = e.NewValue;
            }
        }


        //Font Change Logic

        //Variable
        private string GetFontFamilyName(FontFamily font)
        {
            return font.FamilyNames.Values.FirstOrDefault() ?? font.Source;
        }



        //Load system Fonts
        private void LoadSystemFonts()
        {
            var sortedFonts = Fonts.SystemFontFamilies.OrderBy(f => f.Source).ToList();

            cmbFontCompany.ItemsSource = sortedFonts;
            cmbFontBookType.ItemsSource = sortedFonts;
            cmbFontStartNumber.ItemsSource = sortedFonts;

            cmbFontCompany.DisplayMemberPath = "Source";
            cmbFontBookType.DisplayMemberPath = "Source";
            cmbFontStartNumber.DisplayMemberPath = "Source";

            cmbFontCompany.SelectedItem = sortedFonts.FirstOrDefault(f => f.Source.Contains("Arial Black"));
            cmbFontBookType.SelectedItem = sortedFonts.FirstOrDefault(f => f.Source.Contains("Arial"));
            cmbFontStartNumber.SelectedItem = sortedFonts.FirstOrDefault(f => f.Source.Contains("Arial"));
        }



        //Change Font on Selection_Change
        private void cmbFontSelector_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (sender is ComboBox combo && combo.SelectedItem is FontFamily font)
            {
                if (combo == cmbFontCompany)
                    txtCompany.FontFamily = font;
                else if (combo == cmbFontBookType)
                {
                    txtBookType.FontFamily = font;
                    txtPrice.FontFamily = font;
                }
                else if (combo == cmbFontStartNumber)
                    txtStartNumber.FontFamily = font;
            }
        }


        //Company Name Font
        private void BrowseFont_Company_Click(object sender, RoutedEventArgs e)
        {
            var openDialog = new Microsoft.Win32.OpenFileDialog
            {
                Filter = "Font files (*.ttf;*.otf)|*.ttf;*.otf",
                Title = "Select Custom Font"
            };

            if (openDialog.ShowDialog() == true)
            {
                try
                {
                    var fontUri = new Uri(openDialog.FileName, UriKind.Absolute);
                    var fontFamily = new FontFamily(fontUri, "./#Custom Font");

                    txtCompany.FontFamily = fontFamily;

                    // Add to ComboBox if not already present
                    if (!cmbFontCompany.Items.OfType<FontFamily>().Any(f => f.Source == fontFamily.Source))
                    {
                        cmbFontCompany.Items.Insert(0, fontFamily);
                    }

                    cmbFontCompany.SelectedItem = fontFamily;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("⚠️ Could not load font: " + ex.Message, "Font Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }





        //BookType Font
        private void BrowseFont_BookType_Click(object sender, RoutedEventArgs e)
        {
            var openDialog = new Microsoft.Win32.OpenFileDialog
            {
                Filter = "Font files (*.ttf;*.otf)|*.ttf;*.otf",
                Title = "Select Custom Font"
            };

            if (openDialog.ShowDialog() == true)
            {
                try
                {
                    var fontUri = new Uri(openDialog.FileName, UriKind.Absolute);
                    var fontFamily = new FontFamily(fontUri, "./#Custom Font");

                    txtPrice.FontFamily = fontFamily;
                    txtBookType.FontFamily = fontFamily;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("⚠️ Could not load font: " + ex.Message, "Font Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }


        //StartNumber Font
        private void BrowseFont_StartNumber_Click(object sender, RoutedEventArgs e)
        {
            var openDialog = new Microsoft.Win32.OpenFileDialog
            {
                Filter = "Font files (*.ttf;*.otf)|*.ttf;*.otf",
                Title = "Select Custom Font"
            };

            if (openDialog.ShowDialog() == true)
            {
                try
                {
                    var fontUri = new Uri(openDialog.FileName, UriKind.Absolute);
                    var fontFamily = new FontFamily(fontUri, "./#Custom Font");

                    txtCompany.FontFamily = fontFamily;
                    txtBookType.FontFamily = fontFamily;
                    txtStartNumber.FontFamily = fontFamily;
                    txtPrice.FontFamily = fontFamily;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("⚠️ Could not load font: " + ex.Message, "Font Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }











        //Other Tabs
        //Call Barcode Generator
        private void GenerateBarcodes_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string selectedType = (cmbBarcodeType.SelectedItem as ComboBoxItem)?.Content?.ToString();
                if (string.IsNullOrWhiteSpace(selectedType) ||
                    string.IsNullOrWhiteSpace(txtStartBarcodeNumber.Text) ||
                    string.IsNullOrWhiteSpace(txtNumBarcodes.Text))
                {
                    MessageBox.Show("Please fill in all barcode inputs.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                int start = int.Parse(txtStartBarcodeNumber.Text);
                int count = int.Parse(txtNumBarcodes.Text);
                string[] codes = Enumerable.Range(start, count)
                                           .Select(n => n.ToString("D7")) // pad with leading zeros
                                           .ToArray();

                SaveFileDialog dialog = new SaveFileDialog
                {
                    Filter = "PDF file (*.pdf)|*.pdf",
                    Title = "Save Barcode PDF",
                    FileName = "barcodes_output.pdf"
                };

                if (dialog.ShowDialog() == true)
                {
                    BarcodeGenerator.ExportBarcodesToPDF(codes, selectedType, dialog.FileName);
                    MessageBox.Show("✅ Barcodes PDF generated!", "Done", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("⚠️ Something went wrong: " + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        //Call QR Code Scanner
        private void GenerateQRCode_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string content = txtQRCodeContent.Text.Trim();
                if (string.IsNullOrWhiteSpace(content))
                {
                    MessageBox.Show("Please enter content for the QR code.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var dialog = new SaveFileDialog
                {
                    Filter = "PDF file (*.pdf)|*.pdf",
                    Title = "Save QR Code PDF",
                    FileName = "qr_code_output.pdf"
                };

                if (dialog.ShowDialog() == true)
                {
                    QRCodeGenerator.ExportQRCodeToPDF(content, dialog.FileName);
                    MessageBox.Show("✅ QR Code PDF generated!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("⚠️ Error: " + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }


        //Change Tab on Click
        private void StickerTab_Click(object sender, RoutedEventArgs e)
        {
            MainTabs.SelectedIndex = 0;
        }
        private void BarcodeTab_Click(object sender, RoutedEventArgs e)
        {
            MainTabs.SelectedIndex = 1;
        }
        private void QRCodeTab_Click(object sender, RoutedEventArgs e)
        {
            MainTabs.SelectedIndex = 2;
        }


    }
}
