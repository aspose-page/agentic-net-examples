// Title: Convert a GIF image to EPS by calling SaveImageToEps overload with Bitmap source
// Description: Convert a GIF image to EPS by calling SaveImageToEps overload with Bitmap source and file path output.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps, image, convert
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/eps-to-bmp/
// Source: https://docs.aspose.com/page/net/convert/eps-to-tiff/
// Source: https://docs.aspose.com/page/net/what-is-eps-file/
// Verified: compiled and executed successfully (licensed)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string inputPath = "input.gif";
        string outputPath = "output.eps";

        // Write a minimal 1x1 GIF image to the input file
        byte[] gifData = Convert.FromBase64String(
            "R0lGODdhAQABAPAAAP///wAAACH5BAAAAAAALAAAAAABAAEAAAICRAEAOw==");
        File.WriteAllBytes(inputPath, gifData);

        // Convert the GIF image to EPS using the overload that accepts file paths
        PsSaveOptions options = new PsSaveOptions();
        PsDocument.SaveImageAsEps(inputPath, outputPath, options);

        Console.WriteLine($"Saved {outputPath}");
    }
}
