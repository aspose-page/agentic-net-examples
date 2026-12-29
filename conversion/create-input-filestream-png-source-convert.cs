// Title: Create input FileStream for a PNG source
// Description: Create input FileStream for a PNG source, convert to EPS, and output the EPS to an output FileStream.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps, png, convert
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

        FileStream inputStream = null;
        FileStream outputStream = null;
        try
        {
            inputStream = new FileStream(inputPath, FileMode.Open, FileAccess.Read);
            outputStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write);

            PsDocument.SaveImageAsEps(inputStream, outputStream, new PsSaveOptions());
        }
        finally
        {
            if (inputStream != null) inputStream.Dispose();
            if (outputStream != null) outputStream.Dispose();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
