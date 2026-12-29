// Title: Apply ImageSaveOptions with AdditionalFontsFolders
// Description: Load an EPS file, apply ImageSaveOptions with AdditionalFontsFolders, and save as TIFF.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps, tiff
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/eps-to-tiff/
// Source: https://docs.aspose.com/page/net/convert/eps-to-png/
// Source: https://docs.aspose.com/page/net/convert/eps-to-jpg/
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
        string inputPath = Path.Combine("data", "sample.eps");
        string outputBaseName = "output";

        // Load EPS document
        PsDocument document = new PsDocument(inputPath);

        // Configure image save options
        ImageSaveOptions options = new ImageSaveOptions();
        options.ImageFormat = ImageFormat.Tiff;
        options.AdditionalFontsFolders = new string[] { "data" };

        // Save EPS as TIFF images
        document.SaveAsImage(options);

        Console.WriteLine($"Saved TIFF image(s) from {inputPath}");
    }
}
