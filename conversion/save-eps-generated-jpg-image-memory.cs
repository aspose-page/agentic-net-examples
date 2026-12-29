// Title: Save EPS generated from a JPG image to a memory stream for further processing
// Description: Save EPS generated from a JPG image to a memory stream for further processing.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps, image, jpg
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

class Program
{
    static void Main()
    {
        string inputPath = Path.Combine("data", "sample.jpg");
        string outputPath = "output.eps";

        using (FileStream inputStream = new FileStream(inputPath, FileMode.Open, FileAccess.Read))
        using (MemoryStream epsStream = new MemoryStream())
        {
            PsSaveOptions options = new PsSaveOptions();
            PsDocument.SaveImageAsEps(inputStream, epsStream, options);

            // Write the EPS to a file for verification (optional)
            File.WriteAllBytes(outputPath, epsStream.ToArray());

            Console.WriteLine($"Saved EPS to memory stream ({epsStream.Length} bytes) and file {outputPath}");
        }
    }
}
