// Title: Read a JPG image via FileStream
// Description: Read a JPG image via FileStream, convert to EPS with default PsSaveOptions, and write EPS to a file.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps, image, jpg, convert
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/eps-to-jpg/
// Source: https://docs.aspose.com/page/net/convert/eps-to-png/
// Source: https://docs.aspose.com/page/net/convert/eps-to-bmp/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;
using System.Drawing;

class Program
{
    static void Main()
    {
        string inputPath = Path.Combine("data", "sample.jpg");
        string outputPath = "output.eps";

        var options = new PsSaveOptions();

        using (var input = new FileStream(inputPath, FileMode.Open, FileAccess.Read))
        using (var output = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
        {
            PsDocument.SaveImageAsEps(input, output, options);
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
