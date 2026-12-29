// Title: From an EPS file
// Description: Create a PsDocument from an EPS file, set AdditionalFontsFolders, and convert to TIFF.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps, tiff, convert
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/eps-to-tiff/
// Source: https://docs.aspose.com/page/net/convert/ps-to-tiff/
// Source: https://docs.aspose.com/page/net/convert/eps-to-pdf/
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
        string epsPath = Path.Combine("data", "sample.eps");
        var document = new PsDocument(epsPath);

        var options = new ImageSaveOptions();
        options.ImageFormat = ImageFormat.Tiff;
        options.AdditionalFontsFolders = new string[] { Directory.GetCurrentDirectory() };

        string outDir = ".";
        string fileNameTemplate = "output";

        document.SaveAsImage(options, outDir, fileNameTemplate);

        foreach (var file in Directory.GetFiles(outDir, $"{fileNameTemplate}*.tiff"))
        {
            Console.WriteLine($"Saved {file}");
        }
    }
}
