// Title: Load a transparent bitmap using System
// Description: Load a transparent bitmap using System.Drawing.Bitmap, add as a transparent image to a PS document, and save with default options.
// Category: Images
// Tags: aspose-page, dotnet, csharp, images, image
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
        string dataDir = Path.Combine("data");
        string inputPath = Path.Combine(dataDir, "sample.transparent.png");
        string outputPath = "output.ps";

        using (FileStream outPsStream = new FileStream(outputPath, FileMode.Create))
        {
            PsSaveOptions options = new PsSaveOptions();
            PsDocument document = new PsDocument(outPsStream, options, false);

            document.WriteGraphicsSave();

            using (Bitmap image = new Bitmap(inputPath))
            {
                Matrix matrix = new Matrix(1, 0, 0, 1, 0, 0);
                document.DrawTransparentImage(image, matrix, 255);
            }

            document.WriteGraphicsRestore();
            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
