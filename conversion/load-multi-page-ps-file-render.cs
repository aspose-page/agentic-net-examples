// Title: Load a multi-page PS file
// Description: Load a multi-page PS file, render its pages as TIFF image bytes, and save separate TIFF files.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, image, tiff, page
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/ps-to-tiff/
// Source: https://docs.aspose.com/page/net/convert/xps-to-tiff/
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
        // Path to the multi-page PostScript file
        string inputPath = "data/sample.ps";

        // Load the PS document
        PsDocument document = new PsDocument(inputPath);

        // Set up image save options for TIFF format
        ImageSaveOptions options = new ImageSaveOptions(ImageFormat.Tiff);

        // Convert each page to TIFF bytes
        byte[][] pageImages = document.SaveAsImagesBytes(options);

        // Save each page as a separate TIFF file
        for (int i = 0; i < pageImages.Length; i++)
        {
            string outputPath = $"output_page_{i + 1}.tiff";
            File.WriteAllBytes(outputPath, pageImages[i]);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
