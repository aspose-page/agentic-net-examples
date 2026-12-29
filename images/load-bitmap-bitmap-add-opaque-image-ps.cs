// Title: Load a bitmap using Bitmap
// Description: Load a bitmap using Bitmap, add as an opaque image to a PS document, and save with A4 size options.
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
        string outputPath = "output.ps";
        string imagePath = Path.Combine("data", "sample.bmp");

        using (Stream outPsStream = new FileStream(outputPath, FileMode.Create))
        {
            PsSaveOptions options = new PsSaveOptions(); // default A4 size
            PsDocument document = new PsDocument(outPsStream, options, false);

            document.WriteGraphicsSave();
            document.Translate(0, 0);

            using (Bitmap image = new Bitmap(imagePath))
            {
                Matrix transform = new Matrix();
                transform.Translate(100, 100);
                document.DrawImage(image, transform, Color.Empty);
            }

            document.WriteGraphicsRestore();
            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {Path.GetFullPath(outputPath)}");
    }
}
