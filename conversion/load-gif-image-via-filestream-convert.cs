// Title: Load GIF image via FileStream
// Description: Load GIF image via FileStream, convert to EPS with custom PsSaveOptions, and write EPS to a new FileStream.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps, image, convert
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/eps-to-tiff/
// Source: https://docs.aspose.com/page/net/convert/eps-to-wmf/
// Source: https://docs.aspose.com/page/net/convert/eps-to-png/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using System.Drawing;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string inputPath = Path.Combine("data", "sample.gif");
        string outputPath = "output.eps";

        using (FileStream imageStream = new FileStream(inputPath, FileMode.Open, FileAccess.Read))
        using (FileStream epsStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
        {
            var options = new PsSaveOptions();
            options.Transparent = true;
            PsDocument.SaveImageAsEps(imageStream, epsStream, options);
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
