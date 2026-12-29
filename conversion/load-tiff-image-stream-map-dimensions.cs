// Title: Load a TIFF image from a stream
// Description: Load a TIFF image from a stream, map dimensions, and save to EPS using default PsSaveOptions.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps, image, tiff
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/eps-to-tiff/
// Source: https://docs.aspose.com/page/net/convert/eps-to-png/
// Source: https://docs.aspose.com/page/net/working-with-ps/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using System.Drawing;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string inputPath = Path.Combine("data", "sample.tif");
        string outputPath = "output.eps";

        using (FileStream fs = new FileStream(inputPath, FileMode.Open, FileAccess.Read))
        using (Bitmap bitmap = new Bitmap(fs))
        {
            PsSaveOptions options = new PsSaveOptions();
            PsDocument.SaveImageAsEps(bitmap, outputPath, options);
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
