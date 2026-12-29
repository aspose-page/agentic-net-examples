// Title: With PsDocument
// Description: Load a PS file with PsDocument, configure the documented save options, and save BMP output using image save options.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, image, bmp
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/ps-to-bmp/
// Source: https://docs.aspose.com/page/net/ps/working-with-images/
// Source: https://docs.aspose.com/page/net/ps/working-with-pages/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;
using Aspose.Page.Drawing.Imaging;

class Program
{
    static void Main()
    {
        string inputPath = "data/sample.ps";
        string outputDir = ".";
        string outputTemplate = "output_page";

        // Load the PostScript document
        PsDocument document = new PsDocument(inputPath);

        // Configure image save options for BMP output
        var options = new ImageSaveOptions(
            new Aspose.Page.Drawing.Size(800, 600),
            Aspose.Page.Drawing.Imaging.ImageFormat.Bmp);
        options.Resolution = 300;
        options.SmoothingMode = Aspose.Page.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        options.TryJoinImageFragments = true;

        // Save each page as a BMP image
        document.SaveAsImage(options, outputDir, outputTemplate);

        Console.WriteLine($"Saved BMP images to {outputDir} with template '{outputTemplate}'.");
    }
}
