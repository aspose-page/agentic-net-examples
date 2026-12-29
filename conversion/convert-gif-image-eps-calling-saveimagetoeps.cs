// Title: Convert a GIF image to EPS by calling SaveImageToEps overload with Bitmap source
// Description: Convert a GIF image to EPS by calling SaveImageToEps overload with Bitmap source and file path output.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps, image, convert
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/eps-to-bmp/
// Source: https://docs.aspose.com/page/net/convert/eps-to-tiff/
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
        string inputPath = "data/sample.gif";
        string outputPath = "output.eps";

        using (Bitmap bitmap = new Bitmap(inputPath))
        {
            PsDocument.SaveImageAsEps(bitmap, outputPath, new PsSaveOptions());
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
