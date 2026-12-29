// Title: Load a bitmap using System
// Description: Load a bitmap using System.Drawing.Bitmap, add as an opaque image to a PS document, then close the page before saving.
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

        using (Stream outPsStream = new FileStream(outputPath, FileMode.Create))
        {
            PsSaveOptions options = new PsSaveOptions();

            // Create a 1‑page PS document (not multipaged)
            PsDocument document = new PsDocument(outPsStream, options, false);

            document.WriteGraphicsSave();

            // Load the bitmap and add it as an opaque image
            using (Bitmap image = new Bitmap("data/sample.bmp"))
            {
                Matrix transform = new Matrix(); // identity matrix
                document.DrawImage(image, transform, Color.Empty);
            }

            document.WriteGraphicsRestore();

            // Close the current page before saving
            document.ClosePage();

            // Save the document to the output stream
            document.Save();
        }

        Console.WriteLine($"Saved {Path.GetFullPath(outputPath)}");
    }
}
