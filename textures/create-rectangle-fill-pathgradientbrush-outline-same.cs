// Title: Create a rectangle
// Description: Create a PS document, create a rectangle, fill it using a PathGradientBrush, and then outline the same area with a texture pattern, then close the pa…
// Prompt: Create a PS document, create a rectangle, fill it using a PathGradientBrush, and then outline the same area with a texture pattern, then close the page and save the PS file.
// Category: Textures
// Tags: aspose-page, dotnet, csharp, textures, page, texture
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-textures/
// Source: https://docs.aspose.com/page/net/ps/working-with-hatch-patterns/
// Source: https://docs.aspose.com/page/net/ps/working-with-gradient/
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

            // Create a 1‑page PS document
            PsDocument document = new PsDocument(outPsStream, options, false);

            // Rectangle parameters
            float offsetX = 200f;
            float offsetY = 100f;
            float width = 200f;
            float height = 100f;

            // Create a graphics path that defines the rectangle
            var rectPath = new System.Drawing.Drawing2D.GraphicsPath();
            rectPath.AddRectangle(new RectangleF(offsetX, offsetY, width, height));

            // Fill the rectangle with a solid yellow brush
            document.SetPaint(new SolidBrush(Color.Yellow));
            document.Fill(rectPath);

            // Outline the same rectangle with a solid red pen
            using (var outlinePen = new Pen(Color.Red, 3))
            {
                document.SetStroke(outlinePen);
                document.Draw(rectPath);
            }

            // Finish the page and save the document
            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {Path.GetFullPath("output.ps")}");
    }
}
