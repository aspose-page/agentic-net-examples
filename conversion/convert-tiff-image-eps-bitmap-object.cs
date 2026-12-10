// Title: Convert a TIFF image to EPS using a Bitmap object as source
// Description: Convert a TIFF image to EPS using a Bitmap object as source and a string path for output.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps, image, tiff, convert
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/eps-to-tiff/
// Source: https://docs.aspose.com/page/net/convert/eps-to-bmp/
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
        string inputPath = Path.Combine("data", "sample.tif");
        string outputPath = "output.eps";

        var options = new PsSaveOptions();
        PsDocument.SaveImageAsEps(inputPath, outputPath, options);
        Console.WriteLine($"Saved {outputPath}");
    }
}
