// Title: From a PS file
// Description: Create a PsDocument from a PS file, set AdditionalFontsFolders, and export to BMP.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, bmp
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/ps-to-bmp/
// Source: https://docs.aspose.com/page/net/ps/working-with-pages/
// Source: https://docs.aspose.com/page/net/ps/working-with-images/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using System.Drawing;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;
using Aspose.Page.Drawing.Imaging;

class Program
{
    static void Main()
    {
        string inputPath = "data/sample.ps";
        string outputDirectory = Directory.GetCurrentDirectory();
        string fileNameTemplate = "output";

        PsDocument document = new PsDocument(inputPath);

        var options = new ImageSaveOptions(ImageFormat.Bmp);
        options.AdditionalFontsFolders = new string[] { "data" };

        document.SaveAsImage(options, outputDirectory, fileNameTemplate);

        Console.WriteLine($"Saved BMP images to {outputDirectory}");
    }
}
