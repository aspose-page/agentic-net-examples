// Title: Save EPS generated from a TIFF image to a file using a string path for output location
// Description: Save EPS generated from a TIFF image to a file using a string path for output location.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps, image, tiff
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/eps-to-tiff/
// Source: https://docs.aspose.com/page/net/convert/eps-to-jpg/
// Source: https://docs.aspose.com/page/net/convert/eps-to-png/
// Verified: compiled and executed successfully (evaluation)
using System;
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
            PsDocument.SaveImageAsEps(inputPath, outputPath, new PsSaveOptions());
            Console.WriteLine($"Saved {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            throw;
        }
    }
}
