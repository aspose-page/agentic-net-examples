// Title: Load a bitmap image file
// Description: Create a PS document, load a bitmap image file, create a TextureBrush, and fill a rectangle with the tiled pattern, then close the page and save the…
// Prompt: Create a PS document, load a bitmap image file, create a TextureBrush, and fill a rectangle with the tiled pattern, then close the page and save the PS file.
// Category: Textures
// Tags: aspose-page, dotnet, csharp, textures, image, page
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-textures/
// Source: https://docs.aspose.com/page/net/ps/working-with-hatch-patterns/
// Source: https://docs.aspose.com/page/net/ps/working-with-images/
// Verified: compiled and executed successfully (licensed)
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string dataDir = "data";
        string imagePath = Path.Combine(dataDir, "sample.bmp");
        string outputPath = "output.ps";

        // Create output stream for the PS document
        using (Stream outPsStream = new FileStream(outputPath, FileMode.Create))
        {
            // Create save options (default A4 size)
            PsSaveOptions options = new PsSaveOptions();

            // Create a 1‑page PS document
            PsDocument document = new PsDocument(outPsStream, options, false);

            // Save current graphics state
            document.WriteGraphicsSave();

            // Translate to the desired position
            document.Translate(100, 100);

            // Load bitmap and create a texture brush
            using (Bitmap bitmap = new Bitmap(imagePath))
            {
                TextureBrush textureBrush = new TextureBrush(bitmap, WrapMode.Tile);
                // Set the texture brush as current paint
                document.SetPaint(textureBrush);
            }

            // Create a rectangle path
            GraphicsPath rectPath = new GraphicsPath();
            rectPath.AddRectangle(new RectangleF(0, 0, 200, 100));

            // Fill the rectangle with the texture brush
            document.Fill(rectPath);

            // Restore graphics state
            document.WriteGraphicsRestore();

            // Close the page
            document.ClosePage();

            // Save the document to the stream
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
