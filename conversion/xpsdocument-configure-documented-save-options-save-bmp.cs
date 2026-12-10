// Title: With XpsDocument
// Description: Load a XPS file with XpsDocument, configure the documented save options, and save BMP output using image save options.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, xps, image, bmp
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/xps-to-bmp/
// Source: https://docs.aspose.com/page/net/convert/xps-to-png/
// Source: https://docs.aspose.com/page/net/convert/xps-to-jpg/
// Verified: compiled and executed successfully (licensed)
using System;
using System.IO;
using Aspose.Page.XPS;
using Aspose.Page.XPS.Presentation.Image;

class Program
{
    static void Main()
    {
        string inputPath = "data/input.xps";

        // Ensure the input XPS file exists; create a simple one if not.
        if (!File.Exists(inputPath))
        {
            var doc = new XpsDocument();
            doc.AddPage();
            doc.Save(inputPath);
            Console.WriteLine($"Created sample XPS: {inputPath}");
        }

        // Load the XPS document.
        var document = new XpsDocument(inputPath);

        // Configure BMP save options.
        var options = new BmpSaveOptions
        {
            Resolution = 300,
            PageNumbers = new int[] { 1 }
        };

        // Save the XPS document as BMP images and get the image bytes.
        byte[][][] result = document.SaveAsImageBytes(options);

        // Write each resulting BMP page to a file.
        for (int i = 0; i < result.Length; i++)
        {
            for (int j = 0; j < result[i].Length; j++)
            {
                string outputPath = $"output_{i + 1}_{j + 1}.bmp";
                File.WriteAllBytes(outputPath, result[i][j]);
                Console.WriteLine($"Saved {outputPath}");
            }
        }
    }
}
