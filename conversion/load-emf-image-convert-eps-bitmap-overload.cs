// Title: Load EMF image
// Description: Load EMF image, convert to EPS using Bitmap overload default PsSaveOptions, and store EPS in a cache directory.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps, image, convert
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/eps-to-emf/
// Source: https://docs.aspose.com/page/net/convert/eps-to-wmf/
// Source: https://docs.aspose.com/page/net/convert/eps-to-bmp/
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
        string inputPath = Path.Combine("data", "sample.emf");
        string cacheDir = "cache";
        Directory.CreateDirectory(cacheDir);
        string outputPath = Path.Combine(cacheDir, "sample.eps");

        var options = new PsSaveOptions();

        Bitmap bitmap = new Bitmap(inputPath);
        PsDocument.SaveImageAsEps(bitmap, outputPath, options);

        Console.WriteLine($"Saved {outputPath}");
    }
}
