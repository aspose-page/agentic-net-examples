// Title: That combines texture‑filled rectangles
// Description: Generate a PS file that combines texture‑filled rectangles and texture‑outlined text on a single page.
// Category: Textures
// Tags: aspose-page, dotnet, csharp, textures, text, page, texture
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-textures/
// Source: https://docs.aspose.com/page/net/ps/working-with-text/
// Source: https://docs.aspose.com/page/net/ps/working-with-hatch-patterns/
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
        string texturePath = Path.Combine("data", "sample.bmp");

        // Create save options (default A4 size)
        PsSaveOptions saveOptions = new PsSaveOptions();

        // Create PS document with output stream
        using (FileStream outStream = new FileStream(outputPath, FileMode.Create))
        {
            PsDocument document = new PsDocument(outStream, saveOptions, false);

            // Open a page (width, height)
            document.OpenPage(600, 800);

            // ---------- Texture-filled rectangle ----------
            document.WriteGraphicsSave();
            document.Translate(100, 100);

            using (Bitmap textureBitmap = new Bitmap(texturePath))
            {
                // Create a tiling texture brush
                TextureBrush textureBrush = new TextureBrush(textureBitmap, WrapMode.Tile);
                // Optional scaling of the texture
                Matrix texTransform = new Matrix(2, 0, 0, 1, 0, 0);
                textureBrush.Transform = texTransform;

                // Set brush as current paint
                document.SetPaint(textureBrush);

                // Create rectangle path
                GraphicsPath rectPath = new GraphicsPath();
                rectPath.AddRectangle(new RectangleF(0, 0, 200, 100));

                // Fill rectangle with texture
                document.Fill(rectPath);

                // Stroke rectangle with a red pen (just to show outline)
                document.SetStroke(new Pen(Color.Red, 2));
                document.Draw(rectPath);
            }

            document.WriteGraphicsRestore();

            // ---------- Texture-outlined text ----------
            // Prepare font
            Font textFont = new Font("Arial", 48, FontStyle.Bold);

            // Fill text with texture brush
            using (Bitmap textureBitmap = new Bitmap(texturePath))
            {
                TextureBrush textureBrush = new TextureBrush(textureBitmap, WrapMode.Tile);
                document.FillText("Texture Text", textFont, 100, 250, textureBrush);
            }

            // Outline text with texture pen
            using (Bitmap textureBitmap = new Bitmap(texturePath))
            {
                TextureBrush textureBrush = new TextureBrush(textureBitmap, WrapMode.Tile);
                Pen texturePen = new Pen(textureBrush, 2);
                document.SetStroke(texturePen);
                document.OutlineText("Texture Text", textFont, 100, 350);
            }

            // Close page and save document
            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
