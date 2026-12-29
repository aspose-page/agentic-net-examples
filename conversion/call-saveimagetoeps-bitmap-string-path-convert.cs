// Title: Call SaveImageToEps using a Bitmap
// Description: Call SaveImageToEps using a Bitmap and string path to convert a BMP image to EPS.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps, image, bmp, convert
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/eps-to-bmp/
// Source: https://docs.aspose.com/page/net/what-is-eps-file/
// Source: https://docs.aspose.com/page/net/convert/eps-to-wmf/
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

        Bitmap bitmap = new Bitmap(inputPath);
        var options = new PsSaveOptions();

        PsDocument.SaveImageAsEps(bitmap, outputPath, options);

        Console.WriteLine($"Saved {outputPath}");
    }
}
