// Title: With XpsDocument
// Description: Load a XPS file with XpsDocument, configure the documented save options, and save JPG output using image save options.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, xps, image, jpg
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/xps-to-jpg/
// Source: https://docs.aspose.com/page/net/convert/xps-to-png/
// Source: https://docs.aspose.com/page/net/convert/xps-to-bmp/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using System.Drawing.Drawing2D;
using Aspose.Page.XPS;
using Aspose.Page.XPS.Presentation.Image;

class Program
{
    static void Main()
    {
        string inputPath = Path.Combine("data", "sample.xps");
        var document = new XpsDocument(inputPath);

        var options = new JpegSaveOptions
        {
            SmoothingMode = SmoothingMode.HighQuality,
            Resolution = 300,
            PageNumbers = new[] { 1, 2 }
        };

        byte[][][] result = document.SaveAsImageBytes(options);

        for (int i = 0; i < result.Length; i++)
        {
            for (int j = 0; j < result[i].Length; j++)
            {
                string outputFile = $"output_{i + 1}_{j + 1}.jpg";
                File.WriteAllBytes(outputFile, result[i][j]);
                Console.WriteLine($"Saved {outputFile}");
            }
        }
    }
}
