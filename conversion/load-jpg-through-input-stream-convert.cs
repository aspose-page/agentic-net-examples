// Title: Load a JPG through an input stream
// Description: Load a JPG through an input stream, convert it to EPS, and persist the resulting output stream.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps, jpg, convert
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/eps-to-jpg/
// Source: https://docs.aspose.com/page/net/convert/xps-to-jpg/
// Source: https://docs.aspose.com/page/net/convert/eps-to-png/
// Verified: compiled and executed successfully (evaluation)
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

        var options = new PsSaveOptions();

        using (FileStream inputStream = File.OpenRead(inputPath))
        using (FileStream outputStream = File.Create(outputPath))
        {
            PsDocument.SaveImageAsEps(inputStream, outputStream, options);
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
