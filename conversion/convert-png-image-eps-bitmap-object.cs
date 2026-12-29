// Title: Convert a PNG image to EPS using a Bitmap object as source
// Description: Convert a PNG image to EPS using a Bitmap object as source and a string path for output.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps, image, png, convert
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/eps-to-png/
// Source: https://docs.aspose.com/page/net/convert/eps-to-bmp/
// Source: https://docs.aspose.com/page/net/what-is-eps-file/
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
        string inputPath = Path.Combine("data", "sample.png");
        string outputPath = "output.eps";

        Bitmap bitmap = new Bitmap(inputPath);
        try
        {
            PsSaveOptions options = new PsSaveOptions();
            PsDocument.SaveImageAsEps(bitmap, outputPath, options);
            Console.WriteLine($"Saved {outputPath}");
        }
        finally
        {
            bitmap.Dispose();
        }
    }
}
