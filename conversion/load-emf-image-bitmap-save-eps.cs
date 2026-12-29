// Title: Load an EMF image into a Bitmap
// Description: Load an EMF image into a Bitmap and save as EPS using a file path string.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps, image
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/eps-to-emf/
// Source: https://docs.aspose.com/page/net/supported-file-formats/
// Source: https://docs.aspose.com/page/net/convert/eps-to-bmp/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.Drawing;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string inputPath = "data/sample.emf";
        string outputPath = "output.eps";

        using (Bitmap bitmap = new Bitmap(inputPath))
        {
            PsDocument.SaveImageAsEps(bitmap, outputPath, new PsSaveOptions());
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
