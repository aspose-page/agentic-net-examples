// Title: Create a Bitmap from a PNG file
// Description: Create a Bitmap from a PNG file, convert to EPS, and store the EPS using a memory stream.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps, png, convert
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/eps-to-png/
// Source: https://docs.aspose.com/page/net/convert/eps-to-bmp/
// Source: https://docs.aspose.com/page/net/convert/eps-to-jpg/
// Verified: compiled and executed successfully (licensed)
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

        using (FileStream pngStream = new FileStream(inputPath, FileMode.Open, FileAccess.Read))
        using (MemoryStream epsStream = new MemoryStream())
        {
            PsSaveOptions saveOptions = new PsSaveOptions();
            PsDocument.SaveImageAsEps(pngStream, epsStream, saveOptions);
            epsStream.Position = 0;

            using (FileStream outFile = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
            {
                epsStream.CopyTo(outFile);
            }
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
