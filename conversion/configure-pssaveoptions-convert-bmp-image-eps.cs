// Title: Configure PsSaveOptions
// Description: Configure PsSaveOptions and convert a BMP image to EPS, saving via Bitmap and string path.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps, image, bmp, convert
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/eps-to-bmp/
// Source: https://docs.aspose.com/page/net/convert/eps-to-png/
// Source: https://docs.aspose.com/page/net/what-is-eps-file/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.Drawing;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string inputPath = "data/sample.bmp";
        string outputPath = "output.eps";

        var bitmap = new Bitmap(inputPath);
        var options = new PsSaveOptions();
        options.Transparent = true;

        PsDocument.SaveImageAsEps(bitmap, outputPath, options);
        bitmap.Dispose();

        Console.WriteLine($"Saved {outputPath}");
    }
}
