// Title: Translate the graphics state
// Description: Create a PS document, translate the graphics state, render a rectangle with a HatchBrush, then overlay texture‑outlined text, then close the page and…
// Prompt: Create a PS document, translate the graphics state, render a rectangle with a HatchBrush, then overlay texture‑outlined text, then close the page and save the PS file.
// Category: Textures
// Tags: aspose-page, dotnet, csharp, textures, text, page, texture
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-hatch-patterns/
// Source: https://docs.aspose.com/page/net/ps/working-with-textures/
// Source: https://docs.aspose.com/page/net/ps/working-with-shapes/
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
            PsDocument document = new PsDocument(outPsStream, options, false);

            // Save current graphics state and translate
            document.WriteGraphicsSave();
            document.Translate(100, 100);

            // Create rectangle path
            GraphicsPath rectPath = new GraphicsPath();
            rectPath.AddRectangle(new RectangleF(0, 0, 200, 100));

            // Fill rectangle with hatch pattern
            using (HatchBrush hatchBrush = new HatchBrush(HatchStyle.DiagonalCross, Color.Red, Color.Yellow))
            {
                document.SetPaint(hatchBrush);
                document.Fill(rectPath);
            }

            // Stroke rectangle outline
            using (Pen outlinePen = new Pen(Color.Black, 2))
            {
                document.SetStroke(outlinePen);
                document.Draw(rectPath);
            }

            // Restore graphics state
            document.WriteGraphicsRestore();

            // Prepare texture brush for outlining text
            using (Bitmap textureBitmap = new Bitmap("data/sample.bmp"))
            using (TextureBrush textureBrush = new TextureBrush(textureBitmap, WrapMode.Tile))
            using (Pen texturePen = new Pen(textureBrush, 5))
            {
                Font textFont = new Font("Arial", 48, FontStyle.Bold);
                // Outline text with texture brush
                document.OutlineText("Sample", textFont, 150, 250, texturePen);
            }

            // Close page and save document
            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
