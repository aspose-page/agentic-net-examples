// Title: Batch convert EPS files to PNG while applying AdditionalFontsFolders for missing fonts
// Description: Batch convert EPS files to PNG while applying AdditionalFontsFolders for missing fonts.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps, png, convert
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/eps-to-png/
// Source: https://docs.aspose.com/page/net/convert/eps-to-bmp/
// Source: https://docs.aspose.com/page/net/convert/eps-to-tiff/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;
using Aspose.Page.Drawing.Imaging;

class Program
{
    static void Main()
    {
        string[] epsFiles = Directory.GetFiles("data", "*.eps");
        string outputDir = "output";
        Directory.CreateDirectory(outputDir);

        foreach (string epsPath in epsFiles)
        {
            // Load the EPS document
            PsDocument document = new PsDocument(epsPath);

            // Configure image save options
            ImageSaveOptions options = new ImageSaveOptions(true); // suppress errors
            options.ImageFormat = ImageFormat.Png;
            options.AdditionalFontsFolders = new string[] { "fonts" };

            // Convert to PNG images and get the byte arrays
            byte[][] imagesBytes = document.SaveAsImagesBytes(options);

            // Save each page as a separate PNG file
            for (int i = 0; i < imagesBytes.Length; i++)
            {
                string outPath = Path.Combine(outputDir,
                    $"{Path.GetFileNameWithoutExtension(epsPath)}_{i}.png");
                File.WriteAllBytes(outPath, imagesBytes[i]);
                Console.WriteLine($"Saved {outPath}");
            }
        }
    }
}
