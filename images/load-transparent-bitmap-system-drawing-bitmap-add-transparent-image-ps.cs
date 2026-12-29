// Title: Load a transparent bitmap using System
// Description: Load a transparent bitmap using System.Drawing.Bitmap, add as a transparent image to a PS document, then close the page before saving.
// Category: Images
// Tags: aspose-page, dotnet, csharp, images, image, page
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
        string imagePath = Path.Combine("data", "sample.transparent.png");

        using (Stream outPsStream = new FileStream(outputPath, FileMode.Create))
        {
            // Create save options (default A4 size)
            PsSaveOptions options = new PsSaveOptions();

            // Create a 1-page PS document
            PsDocument document = new PsDocument(outPsStream, options, false);

            // Begin a new graphics state
            document.WriteGraphicsSave();
            document.Translate(100, 100);

            // Load transparent bitmap and add it as a transparent image
            using (Bitmap image = new Bitmap(imagePath))
            {
                // Identity matrix with translation to position the image
                Matrix matrix = new Matrix(1, 0, 0, 1, 0, 0);
                document.DrawTransparentImage(image, matrix, 255);
            }

            // End graphics state
            document.WriteGraphicsRestore();

            // Close the current page
            document.ClosePage();

            // Save the document to the stream
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
