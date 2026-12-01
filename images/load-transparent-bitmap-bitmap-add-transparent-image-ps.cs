// Title: Load a transparent bitmap using Bitmap
// Description: Load a transparent bitmap using Bitmap, add as a transparent image to a PS document, and save to a memory stream.
// Category: Images
// Tags: aspose-page, dotnet, csharp, images, image
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-transparency/
// Source: https://docs.aspose.com/page/net/ps/working-with-images/
// Source: https://docs.aspose.com/page/net/ps/working-with-textures/
// Verified: compiled and executed successfully (licensed)
using System;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Drawing2D;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        // Create a transparent bitmap (100x100) with semi‑transparent red pixels
        using (Bitmap bitmap = new Bitmap(100, 100, PixelFormat.Format32bppArgb))
        {
            for (int x = 0; x < bitmap.Width; x++)
            {
                for (int y = 0; y < bitmap.Height; y++)
                {
                    bitmap.SetPixel(x, y, Color.FromArgb(128, 255, 0, 0));
                }
            }

            // Prepare an in‑memory stream for the PS document
            using (MemoryStream psStream = new MemoryStream())
            {
                // Create save options (default A4 size)
                PsSaveOptions options = new PsSaveOptions();

                // Initialize a PS document that writes to the memory stream
                PsDocument document = new PsDocument(psStream, options, false);

                // Begin a graphics state
                document.WriteGraphicsSave();

                // Optional translation (positioning)
                document.Translate(0, 0);

                // Identity transform matrix
                Matrix transform = new Matrix();

                // Add the transparent image to the document
                document.DrawTransparentImage(bitmap, transform, 255);

                // End the graphics state
                document.WriteGraphicsRestore();

                // Close the page and save the document into the stream
                document.ClosePage();
                document.Save();

                // Write the PS data to a file
                File.WriteAllBytes("output.ps", psStream.ToArray());
            }
        }
    }
}
