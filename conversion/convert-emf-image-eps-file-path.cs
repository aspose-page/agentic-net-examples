// Title: Convert an EMF image to EPS using file path strings with default PsSaveOptions
// Description: Convert an EMF image to EPS using file path strings with default PsSaveOptions.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps, image, convert
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/eps-to-emf/
// Source: https://docs.aspose.com/page/net/convert/eps-to-wmf/
// Source: https://docs.aspose.com/page/net/convert/eps-to-bmp/
// Verified: compiled and executed successfully (evaluation)
using System;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string inputPath = "data/sample.emf";
        string outputPath = "output.eps";

        PsDocument.SaveImageAsEps(inputPath, outputPath, new PsSaveOptions());

        Console.WriteLine($"Saved {outputPath}");
    }
}
