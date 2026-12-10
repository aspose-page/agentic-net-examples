// Title: Add a rectangle filled with a texture brush
// Description: Create a PsDocument, add a rectangle filled with a texture brush, then close the page and save the PS file.
// Category: Textures
// Tags: aspose-page, dotnet, csharp, textures, page, brush, texture
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-textures/
// Source: https://docs.aspose.com/page/net/ps/working-with-shapes/
// Source: https://docs.aspose.com/page/net/ps/working-with-transparency/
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
        string imagePath = Path.Combine("data", "sample.bmp");

        using (Stream outPsStream = new FileStream(outputPath, FileMode.Create))
        {
            PsSaveOptions options = new PsSaveOptions();
            PsDocument document = new PsDocument(outPsStream, options, false);

            // Optional: start a new graphics state
            document.WriteGraphicsSave();

            // Load texture image
            using (Bitmap image = new Bitmap(imagePath))
            {
                // Create texture brush
                TextureBrush textureBrush = new TextureBrush(image, WrapMode.Tile);
                // Example transform (scale X by 2)
                Matrix transform = new Matrix(2, 0, 0, 1, 0, 0);
                textureBrush.Transform = transform;

                // Set brush as current paint
                document.SetPaint(textureBrush);
            }

            // Define rectangle path
            GraphicsPath rectPath = new GraphicsPath();
            rectPath.AddRectangle(new RectangleF(100, 100, 200, 150));

            // Fill rectangle with texture brush
            document.Fill(rectPath);

            // End graphics state
            document.WriteGraphicsRestore();

            // Close page and save document
            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
