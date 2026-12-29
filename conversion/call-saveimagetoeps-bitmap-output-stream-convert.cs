// Title: Call SaveImageToEps using a Bitmap
// Description: Call SaveImageToEps using a Bitmap and output stream to convert a TIFF image to EPS.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps, image, tiff, convert
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/eps-to-tiff/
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
        string inputPath = Path.Combine("data", "sample.tif");
        string outputPath = "output.eps";

        Bitmap bitmap = new Bitmap(inputPath);
        try
        {
            using (FileStream outStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
            {
                PsSaveOptions options = new PsSaveOptions();
                PsDocument.SaveImageAsEps(bitmap, outStream, options);
            }
        }
        finally
        {
            bitmap.Dispose();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
