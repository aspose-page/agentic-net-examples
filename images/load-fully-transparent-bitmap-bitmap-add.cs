// Title: Load a fully transparent bitmap using Bitmap
// Description: Load a fully transparent bitmap using Bitmap, add it to a PS document, and save with default options.
// Category: Images
// Tags: aspose-page, dotnet, csharp, images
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

            // Create a new 1-page PS document
            PsDocument document = new PsDocument(outPsStream, options, false);

            document.WriteGraphicsSave();
            document.Translate(20, 100);

            // Create a fully transparent bitmap (100x100)
            using (Bitmap transparentBitmap = new Bitmap(100, 100, System.Drawing.Imaging.PixelFormat.Format32bppArgb))
            {
                // Ensure all pixels are transparent
                for (int y = 0; y < transparentBitmap.Height; y++)
                {
                    for (int x = 0; x < transparentBitmap.Width; x++)
                    {
                        transparentBitmap.SetPixel(x, y, Color.Transparent);
                    }
                }

                // Add the transparent image to the document
                Matrix transform = new Matrix(1, 0, 0, 1, 0, 0);
                document.DrawTransparentImage(transparentBitmap, transform, 255);
            }

            document.WriteGraphicsRestore();

            // Close the current page and save the document
            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
