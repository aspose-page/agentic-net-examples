// Title: With PsDocument
// Description: Load a PS file with PsDocument, configure the documented save options, and save JPG output using image save options.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, image, jpg
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/ps-to-jpg/
// Source: https://docs.aspose.com/page/net/ps/working-with-images/
// Source: https://docs.aspose.com/page/net/ps/working-with-pages/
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
        string outputDir = "output";

        Directory.CreateDirectory(outputDir);

        using (FileStream psStream = new FileStream(inputPath, FileMode.Open, FileAccess.Read))
        {
            PsDocument document = new PsDocument(psStream);

            ImageSaveOptions options = new ImageSaveOptions(ImageFormat.Jpeg);
            options.SupressErrors = true;

            document.SaveAsImage(options, outputDir, "page");
        }

        Console.WriteLine($"Saved JPG images to {outputDir}");
    }
}
