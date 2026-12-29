// Title: Convert a BMP image to EPS using a Bitmap object as source
// Description: Convert a BMP image to EPS using a Bitmap object as source and a string path for output.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps, image, bmp, convert
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/eps-to-bmp/
// Source: https://docs.aspose.com/page/net/what-is-eps-file/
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
        string inputPath = Path.Combine("data", "sample.bmp");
        string outputPath = "output.eps";

        using (Bitmap bmp = new Bitmap(inputPath))
        {
            PsDocument.SaveImageAsEps(bmp, outputPath, new PsSaveOptions());
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
