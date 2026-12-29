// Title: Convert a PNG image to EPS using default PsSaveOptions with FileStream input
// Description: Convert a PNG image to EPS using default PsSaveOptions with FileStream input and output.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps, image, png, convert
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/eps-to-png/
// Source: https://docs.aspose.com/page/net/convert/eps-to-bmp/
// Source: https://docs.aspose.com/page/net/convert/eps-to-wmf/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string inputPath = Path.Combine("data", "sample.png");
        string outputPath = "output.eps";

        using (FileStream inputStream = new FileStream(inputPath, FileMode.Open, FileAccess.Read))
        using (FileStream outputStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
        {
            PsDocument.SaveImageAsEps(inputStream, outputStream, new PsSaveOptions());
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
