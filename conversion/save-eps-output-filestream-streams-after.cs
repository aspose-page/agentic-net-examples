// Title: Save EPS output using FileStream streams after converting a TIFF image with default settin
// Description: Save EPS output using FileStream streams after converting a TIFF image with default settings.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps, image, tiff
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/eps-to-tiff/
// Source: https://docs.aspose.com/page/net/convert/ps-to-tiff/
// Source: https://docs.aspose.com/page/net/convert/eps-to-bmp/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string inputPath = Path.Combine("data", "sample.tif");
        string outputPath = "output.eps";

        using (FileStream inputStream = new FileStream(inputPath, FileMode.Open, FileAccess.Read))
        using (FileStream outputStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
        {
            PsDocument.SaveImageAsEps(inputStream, outputStream, new PsSaveOptions());
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
