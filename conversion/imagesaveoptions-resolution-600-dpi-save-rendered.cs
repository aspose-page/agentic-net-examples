// Title: Set ImageSaveOptions
// Description: Load an EPS file, set ImageSaveOptions.Resolution to 600 DPI, and save the rendered PNG image.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps, image, png
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/eps-to-png/
// Source: https://docs.aspose.com/page/net/what-is-eps-file/
// Source: https://docs.aspose.com/page/net/supported-file-formats/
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
        string outputDir = Directory.GetCurrentDirectory();

        try
        {
            // Load EPS document
            PsDocument document = new PsDocument(inputPath);

            // Configure image save options
            ImageSaveOptions options = new ImageSaveOptions();
            options.ImageFormat = ImageFormat.Png;
            options.Resolution = 600f; // DPI

            // Convert to image bytes
            byte[][] imagesBytes = document.SaveAsImagesBytes(options);

            // Save each page as PNG
            for (int i = 0; i < imagesBytes.Length; i++)
            {
                string outputPath = Path.Combine(outputDir, $"output_page_{i + 1}.png");
                File.WriteAllBytes(outputPath, imagesBytes[i]);
                Console.WriteLine($"Saved {outputPath}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            throw;
        }
    }
}
