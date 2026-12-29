// Title: Load a transparent bitmap using Bitmap
// Description: Load a transparent bitmap using Bitmap, add as a transparent image to a PS document, and save with A4 size options.
// Category: Images
// Tags: aspose-page, dotnet, csharp, images, image
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-transparency/
// Source: https://docs.aspose.com/page/net/ps/working-with-images/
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
        string inputImagePath = Path.Combine("data", "sample.transparent.png");
        string outputPsPath = "output.ps";

        // Create save options with A4 size (595x842 points) and optional background color
        PsSaveOptions options = new PsSaveOptions();
        // options.BackgroundColor = Color.White; // optional

        // Create output stream for the PostScript document
        using (FileStream outPsStream = new FileStream(outputPsPath, FileMode.Create))
        {
            // Create a 1-page PS document
            PsDocument document = new PsDocument(outPsStream, options, false);

            // Set A4 page size
            document.SetPageSize(595f, 842f);

            document.WriteGraphicsSave();

            // Load transparent bitmap
            using (Bitmap image = new Bitmap(inputImagePath))
            {
                // Identity matrix (no scaling/rotation), place at (0,0)
                Matrix transform = new Matrix(1, 0, 0, 1, 0, 0);

                // Add the image as a transparent image (alpha 255 means fully opaque, but method handles transparency)
                document.DrawTransparentImage(image, transform, 255);
            }

            document.WriteGraphicsRestore();

            // Close the page and save the document
            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {outputPsPath}");
    }
}
