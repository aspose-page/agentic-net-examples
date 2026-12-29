// Title: Load GIF image
// Description: Load GIF image, convert to EPS using Bitmap overload default PsSaveOptions, and place EPS output into a folder.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps, image, convert
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/eps-to-bmp/
// Source: https://docs.aspose.com/page/net/convert/eps-to-tiff/
// Source: https://docs.aspose.com/page/net/convert/eps-to-png/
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
        string inputPath = Path.Combine("data", "sample.gif");
        string outputFolder = "output";
        Directory.CreateDirectory(outputFolder);
        string outputPath = Path.Combine(outputFolder, "sample_converted.eps");

        using (Bitmap bitmap = new Bitmap(inputPath))
        {
            PsSaveOptions options = new PsSaveOptions();
            PsDocument.SaveImageAsEps(bitmap, outputPath, options);
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
