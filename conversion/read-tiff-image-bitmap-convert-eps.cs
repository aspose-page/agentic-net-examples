// Title: Read a TIFF image into a Bitmap
// Description: Read a TIFF image into a Bitmap, convert to EPS, and write the EPS to a FileStream.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps, image, tiff, convert
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/eps-to-tiff/
// Source: https://docs.aspose.com/page/net/what-is-eps-file/
// Source: https://docs.aspose.com/page/net/convert/eps-to-bmp/
// Verified: compiled and executed successfully (licensed)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string inputPath = Path.Combine("data", "sample.tif");
        string outputPath = "output.eps";

        try
        {
            using (FileStream inStream = new FileStream(inputPath, FileMode.Open, FileAccess.Read))
            using (FileStream outStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
            {
                PsDocument.SaveImageAsEps(inStream, outStream, new PsSaveOptions());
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
