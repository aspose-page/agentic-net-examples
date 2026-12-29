// Title: Save EPS output using Bitmap object with string path after converting a JPG image
// Description: Save EPS output using Bitmap object with string path after converting a JPG image.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps, image, jpg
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

        Bitmap bitmap = new Bitmap(inputPath);
        PsSaveOptions options = new PsSaveOptions();

        PsDocument.SaveImageAsEps(bitmap, outputPath, options);

        bitmap.Dispose();

        Console.WriteLine($"Saved {outputPath}");
    }
}
