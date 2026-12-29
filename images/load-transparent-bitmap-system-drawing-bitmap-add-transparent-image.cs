// Title: Load a transparent bitmap using System
// Description: Load a transparent bitmap using System.Drawing.Bitmap, add as a transparent image to a PS document, and save to a file path.
// Category: Images
// Tags: aspose-page, dotnet, csharp, images, image
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-images/
// Source: https://docs.aspose.com/page/net/ps/working-with-transparency/
// Source: https://docs.aspose.com/page/net/ps/working-with-textures/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;
using AsposeColor = Aspose.Page.Drawing.Color;

class Program
{
    static void Main()
    {
        // Create a transparent bitmap (100x100) with semi‑transparent red circle
        using (Bitmap bitmap = new Bitmap(100, 100, System.Drawing.Imaging.PixelFormat.Format32bppArgb))
        {
            // Fill with fully transparent pixels
            for (int y = 0; y < bitmap.Height; y++)
            {
                for (int x = 0; x < bitmap.Width; x++)
                {
                    bitmap.SetPixel(x, y, Color.Transparent);
                }
            }

            // Draw a semi‑transparent red circle by setting pixels manually
            int radius = 50;
            int centerX = 50;
            int centerY = 50;
            for (int y = 0; y < bitmap.Height; y++)
            {
                for (int x = 0; x < bitmap.Width; x++)
                {
                    int dx = x - centerX;
                    int dy = y - centerY;
                    if (dx * dx + dy * dy <= radius * radius)
                    {
                        bitmap.SetPixel(x, y, Color.FromArgb(128, 255, 0, 0));
                    }
                }
            }

            // Prepare output PostScript file
            string outputPath = "transparent_image.ps";
            using (Stream outPsStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
            {
                // Save options with a visible background color
                PsSaveOptions options = new PsSaveOptions
                {
                    BackgroundColor = AsposeColor.FromArgb(240, 240, 240),
                    Transparent = false
                };

                // Create a 1‑page PS document
                PsDocument document = new PsDocument(outPsStream, options, false);

                // Begin graphics state
                document.WriteGraphicsSave();
                document.Translate(50, 50);

                // Add the transparent bitmap as a mask
                Matrix transform = new Matrix(1, 0, 0, 1, 0, 0);
                document.DrawTransparentImage(bitmap, transform, 255);

                // End graphics state and close page
                document.WriteGraphicsRestore();
                document.ClosePage();

                // Save the document
                document.Save();
            }

            Console.WriteLine($"Saved {Path.GetFullPath(outputPath)}");
        }
    }
}
