// Title: Set AdditionalFontsFolders for missing fonts
// Description: Load an EPS file, set AdditionalFontsFolders for missing fonts, and save as PNG.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps, png
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/eps-to-png/
// Source: https://docs.aspose.com/page/net/merge/eps/
// Source: https://docs.aspose.com/page/net/convert/eps-to-bmp/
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
        string inputPath = Path.Combine("data", "sample.eps");
        string outputPath = "output.png";

        // Open EPS file
        using (FileStream psStream = new FileStream(inputPath, FileMode.Open, FileAccess.Read))
        {
            // Load document
            PsDocument document = new PsDocument(psStream);

            // Configure image save options
            ImageSaveOptions options = new ImageSaveOptions(true);
            options.ImageFormat = ImageFormat.Png;
            // Specify additional fonts folder (adjust path as needed)
            options.AdditionalFontsFolders = new string[] { "fonts" };

            // Convert to image bytes
            byte[][] images = document.SaveAsImagesBytes(options);

            // Save first page as PNG
            if (images != null && images.Length > 0)
            {
                File.WriteAllBytes(outputPath, images[0]);
                Console.WriteLine($"Saved {outputPath}");
            }
            else
            {
                Console.WriteLine("No images were generated.");
            }
        }
    }
}
