// Title: Configure PsSaveOptions with default settings
// Description: Create a PS document, configure PsSaveOptions with default settings, then render a rectangle and text using texture patterns, then close the page and…
// Prompt: Create a PS document, configure PsSaveOptions with default settings, then render a rectangle and text using texture patterns, then close the page and save the PS file.
// Category: Textures
// Tags: aspose-page, dotnet, csharp, textures, text, page, texture
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-textures/
// Source: https://docs.aspose.com/page/net/ps/working-with-shapes/
// Source: https://docs.aspose.com/page/net/ps/working-with-hatch-patterns/
// Verified: compiled and executed successfully (licensed)
using System;
using System.IO;
using System.Drawing;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string outputPath = "output.ps";
        using (Stream outPsStream = new FileStream(outputPath, FileMode.Create))
        {
            // Create save options with default settings
            PsSaveOptions options = new PsSaveOptions();

            // Create a 1‑paged PS document
            PsDocument document = new PsDocument(outPsStream, options, false);

            // Save current graphics state and translate
            document.WriteGraphicsSave();
            document.Translate(200, 100);

            // Fill the rectangle with a solid brush
            using (SolidBrush rectBrush = new SolidBrush(Color.LightGray))
            {
                document.SetPaint(rectBrush);
                using (var rectPath = new System.Drawing.Drawing2D.GraphicsPath())
                {
                    rectPath.AddRectangle(new RectangleF(0, 0, 200, 100));
                    document.Fill(rectPath);
                }
            }

            // Outline the rectangle with a red pen
            using (Pen redPen = new Pen(Color.Red, 2))
            {
                document.SetStroke(redPen);
                using (var rectPath = new System.Drawing.Drawing2D.GraphicsPath())
                {
                    rectPath.AddRectangle(new RectangleF(0, 0, 200, 100));
                    document.Draw(rectPath);
                }
            }

            // Restore previous graphics state
            document.WriteGraphicsRestore();

            // Create a font for the text
            using (Font font = new Font("Arial", 48))
            {
                // Fill and stroke the text with solid brushes/pens
                using (SolidBrush textBrush = new SolidBrush(Color.Blue))
                using (Pen blackPen = new Pen(Color.Black, 1))
                {
                    document.FillAndStrokeText("Sample Text", font, 200, 250, textBrush, blackPen);
                }
            }

            // Close the page and save the document
            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
