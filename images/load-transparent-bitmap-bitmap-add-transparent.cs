// Title: Load a transparent bitmap using Bitmap
// Description: Load a transparent bitmap using Bitmap, add as a transparent image to a PS document, and save with default options.
// Category: Images
// Tags: aspose-page, dotnet, csharp, images, image
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-transparency/
// Source: https://docs.aspose.com/page/net/ps/working-with-images/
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
        string inputImagePath = Path.Combine("data", "sample.transparent.png");
        string outputPath = "output.ps";

        PsSaveOptions options = new PsSaveOptions();

        using (FileStream outPsStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
        {
            PsDocument document = new PsDocument(outPsStream, options, false);
            document.WriteGraphicsSave();

            document.Translate(100, 100);

            using (Bitmap image = new Bitmap(inputImagePath))
            {
                Matrix transform = new Matrix();
                transform.Translate(0, 0);
                document.DrawTransparentImage(image, transform, 255);
            }

            document.WriteGraphicsRestore();

            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
