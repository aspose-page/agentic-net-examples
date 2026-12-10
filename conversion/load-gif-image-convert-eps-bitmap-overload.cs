// Title: Load GIF image
// Description: Load GIF image, convert to EPS using Bitmap overload default PsSaveOptions, and place EPS output into a folder.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps, image, convert
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/eps-to-bmp/
// Source: https://docs.aspose.com/page/net/convert/eps-to-tiff/
// Source: https://docs.aspose.com/page/net/convert/eps-to-png/
// Verified: compiled and executed successfully (licensed)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        // Prepare input GIF file
        string inputGifPath = "input.gif";
        byte[] gifBytes = Convert.FromBase64String(
            "R0lGODdhAQABAPAAAP///wAAACH5BAAAAAAALAAAAAABAAEAAAICRAEAOw==");
        File.WriteAllBytes(inputGifPath, gifBytes);

        // Ensure output directory exists
        string outputDir = "output";
        Directory.CreateDirectory(outputDir);
        string outputEpsPath = Path.Combine(outputDir, "output.eps");

        // Convert GIF to EPS using default PsSaveOptions
        PsDocument.SaveImageAsEps(inputGifPath, outputEpsPath, new PsSaveOptions());

        Console.WriteLine($"Saved {outputEpsPath}");
    }
}
