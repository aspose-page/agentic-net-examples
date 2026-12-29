// Title: Stream for a BMP source
// Description: Create FileStream for a BMP source, convert image to EPS, and output the EPS to a memory stream.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps, image, bmp, convert
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/eps-to-bmp/
// Source: https://docs.aspose.com/page/net/convert/eps-to-png/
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
        string inputPath = "data/sample.bmp";
        string outputPath = "output.eps";

        // Open source BMP file
        using (FileStream inputStream = new FileStream(inputPath, FileMode.Open, FileAccess.Read))
        // Prepare memory stream for EPS output
        using (MemoryStream epsMemory = new MemoryStream())
        {
            // Convert image to EPS using default options
            PsSaveOptions options = new PsSaveOptions();
            PsDocument.SaveImageAsEps(inputStream, epsMemory, options);

            // Write EPS from memory to a file for verification
            epsMemory.Position = 0;
            using (FileStream fileOut = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
            {
                epsMemory.CopyTo(fileOut);
            }

            Console.WriteLine($"Saved {outputPath} ({epsMemory.Length} bytes)");
        }
    }
}
