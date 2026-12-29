// Title: Create a Bitmap from a TIFF file
// Description: Create a Bitmap from a TIFF file and save EPS output using an output stream.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps, tiff
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/eps-to-tiff/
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
        string inputPath = Path.Combine("data", "sample.tif");
        string outputPath = "output.eps";

        Bitmap bitmap = new Bitmap(inputPath);

        using (FileStream outStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
        {
            PsSaveOptions saveOptions = new PsSaveOptions();
            PsDocument document = new PsDocument(outStream, saveOptions);

            document.OpenPage(bitmap.Width, bitmap.Height);
            document.DrawImage(bitmap);
            document.ClosePage();

            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
