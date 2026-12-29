// Title: From an EPS file
// Description: Create a PsDocument from an EPS file, set AdditionalFontsFolders, and save as PNG.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps, png
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/eps-to-png/
// Source: https://docs.aspose.com/page/net/merge/eps/
// Source: https://docs.aspose.com/page/net/working-with-ps/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using System.Drawing;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;
using Aspose.Page.Drawing.Imaging;

class Program
{
    static void Main()
    {
        // Input EPS file path
        string epsPath = Path.Combine("data", "sample.eps");
        // Create PsDocument from EPS file
        PsDocument document = new PsDocument(epsPath);

        // Configure image save options
        ImageSaveOptions options = new ImageSaveOptions();
        options.ImageFormat = ImageFormat.Png;
        options.AdditionalFontsFolders = new string[] { "data" };

        // Convert EPS pages to PNG byte arrays
        byte[][] imagesBytes = document.SaveAsImagesBytes(options);

        // Save each page as a PNG file
        for (int i = 0; i < imagesBytes.Length; i++)
        {
            string outputPath = $"output_page{i}.png";
            File.WriteAllBytes(outputPath, imagesBytes[i]);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
