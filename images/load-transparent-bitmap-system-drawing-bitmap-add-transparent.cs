// Title: Load a transparent bitmap using System
// Description: Load a transparent bitmap using System.Drawing.Bitmap, add as a transparent image to a PS document, and save to a memory stream.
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
        // Path to a transparent sample image
        string imagePath = Path.Combine("data", "sample.png");

        // Prepare an in‑memory stream for the PS output
        using (MemoryStream outPsStream = new MemoryStream())
        {
            // Create default save options (A4 size by default)
            PsSaveOptions options = new PsSaveOptions();

            // Initialize a one‑page PS document writing to the memory stream
            PsDocument document = new PsDocument(outPsStream, options, false);
            document.WriteGraphicsSave();

            // Load the transparent bitmap
            using (Bitmap image = new Bitmap(imagePath))
            {
                // Identity matrix (no transformation)
                Matrix transform = new Matrix();

                // Add the transparent image to the document
                document.DrawImage(image, transform, Color.Transparent);
            }

            document.WriteGraphicsRestore();

            // Close the page and save the document into the stream
            document.ClosePage();
            document.Save();

            // Write the resulting PS data to a file
            outPsStream.Position = 0;
            File.WriteAllBytes("output.ps", outPsStream.ToArray());
        }
    }
}
