// Title: Load a transparent bitmap using System
// Description: Load a transparent bitmap using System.Drawing.Bitmap, add as a transparent image to a PS document, and save with A4 size options.
// Category: Images
// Tags: aspose-page, dotnet, csharp, images, image
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-images/
// Source: https://docs.aspose.com/page/net/ps/working-with-transparency/
// Source: https://docs.aspose.com/page/net/ps/working-with-textures/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string inputPath = Path.Combine("data", "sample.transparent.png");
        string outputPath = "output.ps";

        using (FileStream outStream = new FileStream(outputPath, FileMode.Create))
        {
            PsSaveOptions options = new PsSaveOptions();
            options.PageSize = new Aspose.Page.Drawing.Size(595, 842); // A4 size in points
            options.Transparent = true;

            PsDocument document = new PsDocument(outStream, options);
            document.WriteGraphicsSave();

            using (Bitmap image = new Bitmap(inputPath))
            {
                Matrix transform = new Matrix(1, 0, 0, 1, 100, 100);
                document.DrawTransparentImage(image, transform, 255);
            }

            document.WriteGraphicsRestore();
            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
