// Title: Load an EMF image from a relative path
// Description: Load an EMF image from a relative path, convert to EPS, and write result to an absolute location.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps, image, convert
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/eps-to-emf/
// Source: https://docs.aspose.com/page/net/convert/eps-to-wmf/
// Source: https://docs.aspose.com/page/net/what-is-eps-file/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string inputPath = Path.Combine("data", "sample.emf");
        string outputPath = Path.GetFullPath("output.eps");

        PsDocument.SaveImageAsEps(inputPath, outputPath, new PsSaveOptions());

        Console.WriteLine($"Saved {outputPath}");
    }
}
