// Title: Convert a JPEG image to EPS format
// Description: Convert a JPEG image to EPS format and store the EPS output in a folder.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps, image, convert
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/eps-to-jpg/
// Source: https://docs.aspose.com/page/net/convert/eps-to-png/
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
        string inputPath = Path.Combine("data", "sample.jpg");
        string outputPath = "output.eps";

        // Convert JPEG to EPS
        PsDocument.SaveImageAsEps(inputPath, outputPath, new PsSaveOptions());

        Console.WriteLine($"Saved {outputPath}");
    }
}
