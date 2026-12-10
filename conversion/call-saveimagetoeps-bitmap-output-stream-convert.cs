// Title: Call SaveImageToEps using a Bitmap
// Description: Call SaveImageToEps using a Bitmap and output stream to convert a TIFF image to EPS.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps, image, tiff, convert
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/eps-to-tiff/
// Source: https://docs.aspose.com/page/net/convert/eps-to-bmp/
// Source: https://docs.aspose.com/page/net/convert/eps-to-png/
// Verified: compiled and executed successfully (licensed)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string inputPath = "data/sample.tif";
        string outputPath = "output.eps";

        try
        {
            using (FileStream inStream = new FileStream(inputPath, FileMode.Open, FileAccess.Read))
            using (FileStream outStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
            {
                PsSaveOptions options = new PsSaveOptions();
                PsDocument.SaveImageAsEps(inStream, outStream, options);
            }

            Console.WriteLine($"Saved {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            throw;
        }
    }
}
