// Title: Embed a transparent BMP image using the transparent-image drawing operation
// Description: Create a PS document, embed a transparent BMP image using the transparent-image drawing operation and set its position, close the page, and save the…
// Prompt: Create a PS document, embed a transparent BMP image using the transparent-image drawing operation and set its position, close the page, and save the PS file.
// Category: Transparency
// Tags: aspose-page, dotnet, csharp, transparency, image, bmp, page
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-images/
// Source: https://docs.aspose.com/page/net/ps/working-with-transparency/
// Source: https://docs.aspose.com/page/net/ps/working-with-textures/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Drawing2D;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string outputPath = "output.ps";

        // Create a transparent BMP image in memory
        int imgWidth = 200;
        int imgHeight = 200;
        using (Bitmap bmp = new Bitmap(imgWidth, imgHeight, PixelFormat.Format32bppArgb))
        {
            // Fill with semi‑transparent red
            for (int y = 0; y < imgHeight; y++)
            {
                for (int x = 0; x < imgWidth; x++)
                {
                    // 128 alpha (50% transparent), red color
                    bmp.SetPixel(x, y, Color.FromArgb(128, 255, 0, 0));
                }
            }

            // Save options for the PS document
            PsSaveOptions psOptions = new PsSaveOptions();

            // Create the PS document writing to a file stream
            using (FileStream outPsStream = new FileStream(outputPath, FileMode.Create))
            {
                // false = single‑page document
                PsDocument document = new PsDocument(outPsStream, psOptions, false);

                // Save current graphics state
                document.WriteGraphicsSave();

                // Translate to desired position (e.g., 100, 100)
                document.Translate(100f, 100f);

                // Create a transformation matrix for the image (no scaling, just position)
                Matrix imgMatrix = new Matrix(1, 0, 0, 1, 0, 0);

                // Add the transparent image to the document
                // The third parameter is the alpha threshold (255 means use full alpha channel)
                document.DrawTransparentImage(bmp, imgMatrix, 255);

                // Restore graphics state
                document.WriteGraphicsRestore();

                // Close the page
                document.ClosePage();

                // Save the PS document
                document.Save();
            }
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
