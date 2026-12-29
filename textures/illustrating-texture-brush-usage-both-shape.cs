// Title: Illustrating texture brush usage for both shape filling
// Description: Generate a PS file illustrating texture brush usage for both shape filling and text outlining.
// Category: Textures
// Tags: aspose-page, dotnet, csharp, textures, text, shape, brush, texture
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-textures/
// Source: https://docs.aspose.com/page/net/ps/working-with-hatch-patterns/
// Source: https://docs.aspose.com/page/net/ps/working-with-gradient/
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
        string outputPath = "AddTextureTilingPattern_outPS.ps";
        using (Stream outPsStream = new FileStream(outputPath, FileMode.Create))
        {
            PsSaveOptions options = new PsSaveOptions(); // default A4 size
            PsDocument document = new PsDocument(outPsStream, options, false);

            // Save current graphics state
            document.WriteGraphicsSave();
            // Translate to position where we will draw
            document.Translate(200, 100);

            // Create texture brush from bitmap
            using (Bitmap image = new Bitmap("data/sample.bmp"))
            {
                TextureBrush textureBrush = new TextureBrush(image, WrapMode.Tile);
                // Scale texture in X direction
                Matrix transform = new Matrix(2, 0, 0, 1, 0, 0);
                textureBrush.Transform = transform;

                // Set texture brush as current paint
                document.SetPaint(textureBrush);

                // Create rectangle path
                GraphicsPath rectPath = new GraphicsPath();
                rectPath.AddRectangle(new RectangleF(0, 0, 200, 100));

                // Fill rectangle with texture
                document.Fill(rectPath);

                // Get current paint (texture brush) for later use
                Brush currentPaint = document.GetPaint();

                // Set red stroke for rectangle outline
                document.SetStroke(new Pen(new SolidBrush(Color.Red), 2));
                // Stroke rectangle
                document.Draw(rectPath);

                // Restore previous graphics state
                document.WriteGraphicsRestore();

                // Prepare font
                using (Font font = new Font("Arial", 48, FontStyle.Bold))
                {
                    // Fill text with texture brush
                    document.SetPaint(currentPaint);
                    document.FillText("Texture", font, 0, 150);

                    // Outline text with texture brush
                    Pen texturePen = new Pen(currentPaint, 2);
                    document.SetStroke(texturePen);
                    document.OutlineText("Texture", font, 0, 150);
                }
            }

            // Close the page and save the document
            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {Path.GetFullPath("AddTextureTilingPattern_outPS.ps")}");
    }
}
