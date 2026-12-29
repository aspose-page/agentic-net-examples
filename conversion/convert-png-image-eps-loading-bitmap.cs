// Title: Convert a PNG image to EPS by loading from a Bitmap object
// Description: Convert a PNG image to EPS by loading from a Bitmap object and saving to a memory stream.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps, image, png, convert
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/eps-to-png/
// Source: https://docs.aspose.com/page/net/convert/eps-to-bmp/
// Source: https://docs.aspose.com/page/net/convert/eps-to-jpg/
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
        string inputPath = Path.Combine("data", "sample.png");
        string outputPath = "output.eps";

        using (Bitmap bitmap = new Bitmap(inputPath))
        {
            PsSaveOptions options = new PsSaveOptions();

            using (MemoryStream ms = new MemoryStream())
            {
                PsDocument.SaveImageAsEps(bitmap, ms, options);
                File.WriteAllBytes(outputPath, ms.ToArray());
            }
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
