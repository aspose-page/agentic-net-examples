// Title: Create a Bitmap from a JPG file
// Description: Create a Bitmap from a JPG file and convert to EPS using default PsSaveOptions.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps, jpg, convert
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/eps-to-jpg/
// Source: https://docs.aspose.com/page/net/convert/eps-to-bmp/
// Source: https://docs.aspose.com/page/net/what-is-eps-file/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.Drawing;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string inputPath = "data/sample.jpg";
        string outputPath = "output.eps";

        using (Bitmap bitmap = new Bitmap(inputPath))
        {
            PsDocument.SaveImageAsEps(bitmap, outputPath, new PsSaveOptions());
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
