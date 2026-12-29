// Title: Load a transparent bitmap using Bitmap
// Description: Load a transparent bitmap using Bitmap, add as a transparent image to a PS document, and save to a file path.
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
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string inputPath = "data/sample.transparent.png";
        string outputPath = "transparent_output.ps";

        // Create save options (default A4 size)
        PsSaveOptions options = new PsSaveOptions();

        // Create a new 1‑page PS document
        PsDocument document = new PsDocument(outputPath, options, false);

        // Begin a graphics state
        document.WriteGraphicsSave();

        // Load the transparent bitmap and add it as a transparent image
        using (Bitmap bitmap = new Bitmap(inputPath))
        {
            // Identity matrix (no transformation)
            Matrix transform = new Matrix();

            // 255 = full opacity for the mask handling (as in Aspose examples)
            document.DrawTransparentImage(bitmap, transform, 255);
        }

        // End the graphics state
        document.WriteGraphicsRestore();

        // Close the page and save the document
        document.ClosePage();
        document.Save();

        Console.WriteLine($"Saved {outputPath}");
    }
}
