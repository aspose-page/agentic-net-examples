// Title: Create a PsSaveOptions object
// Description: Create a PsSaveOptions object, then convert a GIF Bitmap to EPS and store file in a reports directory.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps, convert
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/working-with-ps/
// Source: https://docs.aspose.com/page/net/convert/eps-to-bmp/
// Source: https://docs.aspose.com/page/net/convert/eps-to-png/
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
        string inputPath = Path.Combine("data", "sample.gif");
        string reportsDir = "reports";
        Directory.CreateDirectory(reportsDir);
        string outputPath = Path.Combine(reportsDir, "sample_converted.eps");

        var options = new PsSaveOptions();

        using (Bitmap bitmap = new Bitmap(inputPath))
        {
            PsDocument.SaveImageAsEps(bitmap, outputPath, options);
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
