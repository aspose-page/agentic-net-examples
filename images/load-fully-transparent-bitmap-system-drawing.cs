// Title: Load a fully transparent bitmap using System
// Description: Load a fully transparent bitmap using System.Drawing.Bitmap, add it to a PS document, and save with default options.
// Category: Images
// Tags: aspose-page, dotnet, csharp, images
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-images/
// Source: https://docs.aspose.com/page/net/ps/working-with-transparency/
// Source: https://docs.aspose.com/page/net/ps/working-with-textures/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string inputPath = Path.Combine("data", "sample.transparent.png");
        string outputPath = "output.ps";

        using (Stream outPsStream = new FileStream(outputPath, FileMode.Create))
        {
            PsSaveOptions options = new PsSaveOptions();
            PsDocument document = new PsDocument(outPsStream, options, false);

            document.WriteGraphicsSave();
            document.Translate(0, 0);

            using (Bitmap image = new Bitmap(inputPath))
            {
                // Add the transparent image to the PS document
                document.DrawTransparentImage(image, new Matrix(1, 0, 0, 1, 0, 0), 255);
            }

            document.WriteGraphicsRestore();
            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
