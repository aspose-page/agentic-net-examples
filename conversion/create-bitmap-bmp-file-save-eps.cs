// Title: Create a Bitmap from a BMP file
// Description: Create a Bitmap from a BMP file and save EPS output using a string destination.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps, bmp
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/eps-to-bmp/
// Source: https://docs.aspose.com/page/net/convert/eps-to-png/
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
        string inputPath = "data/sample.bmp";
        string outputPath = "output.eps";

        Bitmap bitmap = new Bitmap(inputPath);
        PsSaveOptions saveOptions = new PsSaveOptions();
        PsDocument psDocument = new PsDocument(outputPath, saveOptions);
        psDocument.DrawImage(bitmap);
        psDocument.Save();

        Console.WriteLine($"Saved {outputPath}");
    }
}
