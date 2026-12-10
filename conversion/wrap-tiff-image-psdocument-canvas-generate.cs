// Title: Wrap a TIFF image in a PsDocument canvas
// Description: Wrap a TIFF image in a PsDocument canvas and generate an EPS file preserving original size.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps, image, tiff
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/eps-to-tiff/
// Source: https://docs.aspose.com/page/net/convert/ps-to-tiff/
// Source: https://docs.aspose.com/page/net/convert/eps-to-png/
// Verified: compiled and executed successfully (licensed)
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
            // Create save options; you can customize further if needed
            PsSaveOptions saveOptions = new PsSaveOptions();

            // Convert the TIFF image to EPS while preserving its original size
            PsDocument.SaveImageAsEps(inputPath, outputPath, saveOptions);

            Console.WriteLine($"Saved {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            throw;
        }
    }
}
