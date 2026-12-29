// Title: Convert JPG to EPS using only string parameters while applying default PsSaveOptions
// Description: Convert JPG to EPS using only string parameters while applying default PsSaveOptions.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps, jpg, convert
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/eps-to-jpg/
// Source: https://docs.aspose.com/page/net/convert/ps-to-jpg/
// Source: https://docs.aspose.com/page/net/convert/eps-to-png/
// Verified: compiled and executed successfully (evaluation)
using System;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string inputPath = "data/sample.jpg";
        string outputPath = "output.eps";
        var options = new PsSaveOptions();
        PsDocument.SaveImageAsEps(inputPath, outputPath, options);
        Console.WriteLine($"Saved {outputPath}");
    }
}
