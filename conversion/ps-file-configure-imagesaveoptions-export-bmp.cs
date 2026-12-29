// Title: From a PS file
// Description: Create a PsDocument from a PS file, configure ImageSaveOptions, and export to BMP.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, bmp
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/ps-to-bmp/
// Source: https://docs.aspose.com/page/net/convert/ps-to-png/
// Source: https://docs.aspose.com/page/net/convert/ps-to-jpg/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;
using Aspose.Page.Drawing.Imaging;

class Program
{
    static void Main()
    {
        string inputPath = Path.Combine("data", "sample.ps");
        var document = new PsDocument(inputPath);
        var options = new ImageSaveOptions(ImageFormat.Bmp);
        string outputDir = ".";
        string fileNameTemplate = "output_page_{0}.bmp";
        document.SaveAsImage(options, outputDir, fileNameTemplate);
        Console.WriteLine($"Saved BMP images to {outputDir}");
    }
}
