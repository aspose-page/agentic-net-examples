// Title: Create input FileStream for GIF
// Description: Create input FileStream for GIF and output FileStream for EPS, then perform conversion using default PsSaveOptions.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/eps-to-tiff/
// Source: https://docs.aspose.com/page/net/convert/eps-to-wmf/
// Source: https://docs.aspose.com/page/net/convert/eps-to-png/
// Verified: compiled and executed successfully (licensed)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string inputPath = "input.gif";
        string outputPath = "output.eps";

        // Create a minimal 1x1 GIF if it does not exist
        if (!File.Exists(inputPath))
        {
            byte[] gifData = Convert.FromBase64String("R0lGODdhAQABAPAAAP///wAAACH5BAAAAAAALAAAAAABAAEAAAICRAEAOw==");
            File.WriteAllBytes(inputPath, gifData);
        }

        // Perform conversion from GIF to EPS using default PsSaveOptions
        using (FileStream inputStream = new FileStream(inputPath, FileMode.Open, FileAccess.Read))
        using (FileStream outputStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
        {
            PsDocument.SaveImageAsEps(inputStream, outputStream, new PsSaveOptions());
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
