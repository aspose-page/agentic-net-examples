// Title: Execute EMF to EPS conversion using SaveImageToEps overload that accepts Bitmap source
// Description: Execute EMF to EPS conversion using SaveImageToEps overload that accepts Bitmap source and output stream with default options.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/eps-to-emf/
// Source: https://docs.aspose.com/page/net/convert/eps-to-bmp/
// Source: https://docs.aspose.com/page/net/convert/eps-to-png/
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
        string inputPath = Path.Combine("data", "sample.emf");
        string outputPath = "output_from_emf.eps";

        using (Bitmap bitmap = new Bitmap(inputPath))
        using (FileStream outStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
        {
            PsDocument.SaveImageAsEps(bitmap, outStream, new PsSaveOptions());
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
