// Title: Generate EPS from a JPG image using default PsSaveOptions without additional parameters
// Description: Generate EPS from a JPG image using default PsSaveOptions without additional parameters.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps, image, jpg
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/eps-to-jpg/
// Source: https://docs.aspose.com/page/net/convert/ps-to-jpg/
// Source: https://docs.aspose.com/page/net/convert/eps-to-png/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string inputPath = Path.Combine("data", "sample.jpg");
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
