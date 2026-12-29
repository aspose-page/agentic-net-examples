// Title: Set PngSaveOptions
// Description: Load an XPS file, set PngSaveOptions.Resolution to 72 DPI, and save the rendered PNG files.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, xps, png
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/xps-to-png/
// Source: https://docs.aspose.com/page/net/convert/xps-to-jpg/
// Source: https://docs.aspose.com/page/net/convert/xps-to-bmp/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using Aspose.Page.XPS;
using Aspose.Page.XPS.Presentation.Image;

class Program
{
    static void Main()
    {
        // Create a simple XPS document and save it to a file
        string xpsPath = "sample.xps";
        var creator = new XpsDocument();
        creator.AddPage(); // add a default page
        creator.Save(xpsPath);
        Console.WriteLine($"Created {xpsPath}");

        // Load the XPS document from the file
        var document = new XpsDocument(xpsPath);

        // Set PNG save options with 72 DPI resolution
        var options = new PngSaveOptions
        {
            Resolution = 72f
        };

        // Render the XPS document to PNG byte arrays
        byte[][][] result = document.SaveAsImageBytes(options);

        // Save each rendered page as a PNG file
        for (int i = 0; i < result.Length; i++)
        {
            for (int j = 0; j < result[i].Length; j++)
            {
                string outputPath = $"output_{i + 1}_{j + 1}.png";
                File.WriteAllBytes(outputPath, result[i][j]);
                Console.WriteLine($"Saved {outputPath}");
            }
        }
    }
}
