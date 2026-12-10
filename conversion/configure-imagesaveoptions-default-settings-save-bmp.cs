// Title: Configure ImageSaveOptions with default settings
// Description: Load an XPS document, configure ImageSaveOptions with default settings, and save as BMP.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, xps, bmp
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/xps-to-bmp/
// Source: https://docs.aspose.com/page/net/convert/ps-to-bmp/
// Source: https://docs.aspose.com/page/net/convert/xps-to-png/
// Verified: compiled and executed successfully (licensed)
using System;
using System.IO;
using Aspose.Page.XPS;
using Aspose.Page.XPS.Presentation.Image;

class Program
{
    static void Main()
    {
        // Prepare a simple XPS file if it does not exist
        string inputPath = "input.xps";
        if (!File.Exists(inputPath))
        {
            var doc = new XpsDocument();
            doc.Save(inputPath);
        }

        // Load the XPS document
        var document = new XpsDocument(inputPath);

        // Configure ImageSaveOptions with default settings (BMP format)
        var options = new BmpSaveOptions();

        // Save the XPS document as BMP images and get the image bytes
        byte[][][] images = document.SaveAsImageBytes(options);

        // Write each resulting BMP to a file
        for (int i = 0; i < images.Length; i++)
        {
            for (int j = 0; j < images[i].Length; j++)
            {
                string outputPath = $"output_{i + 1}_{j + 1}.bmp";
                File.WriteAllBytes(outputPath, images[i][j]);
                Console.WriteLine($"Saved {outputPath}");
            }
        }
    }
}
