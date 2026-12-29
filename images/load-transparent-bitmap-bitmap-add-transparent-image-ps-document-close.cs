// Title: Load a transparent bitmap using Bitmap
// Description: Load a transparent bitmap using Bitmap, add as a transparent image to a PS document, then close the page before saving.
// Category: Images
// Tags: aspose-page, dotnet, csharp, images, image, page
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
        string outputPath = "AddTransparentImage_outPS.ps";
        string imagePath = Path.Combine("data", "sample.transparent.png");

        using (FileStream outPsStream = new FileStream(outputPath, FileMode.Create))
        {
            PsSaveOptions options = new PsSaveOptions();
            // optional: set a background color to visualize transparency
            // options.BackgroundColor = Color.FromArgb(211, 8, 48);

            PsDocument document = new PsDocument(outPsStream, options, false);

            document.WriteGraphicsSave();
            document.Translate(20, 100);

            using (Bitmap image = new Bitmap(imagePath))
            {
                // Add the image as a transparent image with full opacity (255)
                Matrix transform = new Matrix(1, 0, 0, 1, 100, 0);
                document.DrawTransparentImage(image, transform, 255);
            }

            document.WriteGraphicsRestore();

            // Close current page
            document.ClosePage();

            // Save the document
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
