// Title: Open a PNG image stream
// Description: Open a PNG image stream, convert to EPS using PsSaveOptions, and save EPS to a specified file path.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps, image, png, convert
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/eps-to-png/
// Source: https://docs.aspose.com/page/net/convert/eps-to-bmp/
// Source: https://docs.aspose.com/page/net/working-with-ps/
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

        using (FileStream imageStream = new FileStream(inputPath, FileMode.Open, FileAccess.Read))
        using (FileStream epsStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
        {
            PsSaveOptions options = new PsSaveOptions();
            PsDocument.SaveImageAsEps(imageStream, epsStream, options);
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
