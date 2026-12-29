// Title: Load a TIFF image from a file path
// Description: Load a TIFF image from a file path, convert to EPS, and save to a file path.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps, image, tiff, convert
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/eps-to-tiff/
// Source: https://docs.aspose.com/page/net/what-is-eps-file/
// Source: https://docs.aspose.com/page/net/convert/eps-to-png/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string inputPath = Path.Combine("data", "sample.tif");
        string outputPath = "output.eps";

        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        PsDocument.SaveImageAsEps(inputPath, outputPath, new PsSaveOptions());

        Console.WriteLine($"Saved {outputPath}");
    }
}
