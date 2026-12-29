// Title: Add a rectangle filled with a texture brush
// Description: Create a PsDocument, add a rectangle filled with a texture brush, then close the page and save the PS file.
// Category: Textures
// Tags: aspose-page, dotnet, csharp, textures, page, brush, texture
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-textures/
// Source: https://docs.aspose.com/page/net/ps/working-with-shapes/
// Source: https://docs.aspose.com/page/net/ps/working-with-transparency/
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
        // Create save options (default)
        PsSaveOptions options = new PsSaveOptions();

        // Create output stream for the PS file
        using (FileStream outPsStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
        {
            // Create a 1‑page PS document (multipaged = false)
            PsDocument document = new PsDocument(outPsStream, options, false);

            // Open a page with desired size (e.g., 600x800 points)
            document.OpenPage(600f, 800f);

            // Load texture image
            Bitmap textureImage = new Bitmap("data/sample.bmp");

            // Create texture brush
            TextureBrush textureBrush = new TextureBrush(textureImage, WrapMode.Tile);

            // Optionally apply a transform to the brush (e.g., scale)
            Matrix brushTransform = new Matrix(1f, 0f, 0f, 1f, 0f, 0f);
            textureBrush.Transform = brushTransform;

            // Set the texture brush as current paint
            document.SetPaint(textureBrush);

            // Define a rectangle path
            GraphicsPath rectPath = new GraphicsPath();
            rectPath.AddRectangle(new RectangleF(100f, 100f, 200f, 150f));

            // Fill the rectangle with the texture brush
            document.Fill(rectPath);

            // Close the page and save the document
            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
