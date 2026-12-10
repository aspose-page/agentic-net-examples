// Title: Embed a transparent TIFF image using the transparent-image drawing operation
// Description: Create a PS document, embed a transparent TIFF image using the transparent-image drawing operation and align to page margin, close the page, and save…
// Prompt: Create a PS document, embed a transparent TIFF image using the transparent-image drawing operation and align to page margin, close the page, and save the PS file.
// Category: Transparency
// Tags: aspose-page, dotnet, csharp, transparency, image, tiff, page
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-images/
// Source: https://docs.aspose.com/page/net/ps/working-with-transparency/
// Source: https://docs.aspose.com/page/net/convert/ps-to-tiff/
// Verified: compiled and executed successfully (licensed)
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

        using (Stream outPsStream = new FileStream(outputPath, FileMode.Create))
        {
            var saveOptions = new PsSaveOptions();

            // Create a 1‑page PS document
            var document = new PsDocument(outPsStream, saveOptions, false);

            // Save current graphics state
            document.WriteGraphicsSave();

            // Align image to page margin (e.g., 50 points from left and top)
            float margin = 50f;
            document.Translate(margin, margin);

            // Load transparent TIFF image
            using (Bitmap image = new Bitmap("data/sample.tif"))
            {
                // Identity transformation matrix
                var matrix = new Matrix();

                // Add the image as a transparent image (mask)
                document.DrawTransparentImage(image, matrix, 255);
            }

            // Restore graphics state
            document.WriteGraphicsRestore();

            // Close the page and save the document
            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
