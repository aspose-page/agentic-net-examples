// Title: Load EMF image
// Description: Load EMF image, convert to EPS using Bitmap source overload, and store EPS file in a temporary directory.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps, image, convert
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/eps-to-emf/
// Source: https://docs.aspose.com/page/net/what-is-eps-file/
// Source: https://docs.aspose.com/page/net/convert/eps-to-wmf/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.Drawing;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string inputPath = Path.Combine("data", "sample.emf");
        string outputDir = "temp";
        string outputPath = Path.Combine(outputDir, "sample_converted.eps");

        Directory.CreateDirectory(outputDir);

        using (Bitmap bitmap = new Bitmap(inputPath))
        {
            var options = new PsSaveOptions();
            PsDocument.SaveImageAsEps(bitmap, outputPath, options);
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
