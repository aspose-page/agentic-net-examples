// Title: Wrap a TIFF image in a PsDocument canvas
// Description: Wrap a TIFF image in a PsDocument canvas and generate an EPS file preserving original size.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps, image, tiff
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/eps-to-tiff/
// Source: https://docs.aspose.com/page/net/convert/ps-to-tiff/
// Source: https://docs.aspose.com/page/net/convert/eps-to-png/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.Drawing;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;
using AsposeSize = Aspose.Page.Drawing.Size;

class Program
{
    static void Main()
    {
        string inputPath = "data/sample.tif";
        string outputPath = "output.eps";

        using (Bitmap bitmap = new Bitmap(inputPath))
        {
            var options = new PsSaveOptions
            {
                PageSize = new AsposeSize(bitmap.Width, bitmap.Height)
            };

            PsDocument.SaveImageAsEps(bitmap, outputPath, options);
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
