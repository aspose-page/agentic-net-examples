// Title: Load a PNG bitmap
// Description: Load a PNG bitmap, convert its image content to EPS, and save the EPS output stream.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps, image, png, convert
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/eps-to-png/
// Source: https://docs.aspose.com/page/net/convert/eps-to-bmp/
// Source: https://docs.aspose.com/page/net/what-is-eps-file/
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
        string inputPath = Path.Combine("data", "sample.png");
        string outputPath = "output.eps";

        using (var bitmap = new Bitmap(inputPath))
        using (var outStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
        {
            PsDocument.SaveImageAsEps(bitmap, outStream, new PsSaveOptions());
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
