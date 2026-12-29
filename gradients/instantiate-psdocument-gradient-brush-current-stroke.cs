// Title: Instantiate a PsDocument
// Description: Instantiate a PsDocument, set a gradient brush as current stroke, outline text, and save.
// Category: Gradients
// Tags: aspose-page, dotnet, csharp, gradients, text, gradient, brush
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-gradient/
// Source: https://docs.aspose.com/page/net/ps/working-with-textures/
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
        string outputPath = "gradient_out.ps";

        // Create save options (default A4 size)
        PsSaveOptions options = new PsSaveOptions();

        // Create output stream for the PostScript document
        using (FileStream outStream = new FileStream(outputPath, FileMode.Create))
        {
            // Create a 1‑page PS document
            PsDocument document = new PsDocument(outStream, options, false);

            // Define rectangle dimensions and position
            float rectX = 200f;
            float rectY = 100f;
            float rectWidth = 200f;
            float rectHeight = 100f;

            // Create a linear gradient brush covering the rectangle
            RectangleF rect = new RectangleF(0, 0, rectWidth, rectHeight);
            LinearGradientBrush gradientBrush = new LinearGradientBrush(
                rect,
                Color.FromArgb(150, 0, 0, 0),
                Color.FromArgb(50, 40, 128, 70),
                0f);

            // Transform the brush to the rectangle's position on the page
            Matrix brushTransform = new Matrix(rectWidth, 0, 0, rectHeight, rectX, rectY);
            gradientBrush.Transform = brushTransform;

            // Create a pen with the gradient brush
            Pen gradientPen = new Pen(gradientBrush, 5f);

            // Set the gradient pen as the current stroke
            document.SetStroke(gradientPen);

            // Outline the text using the current gradient stroke
            Font textFont = new Font("Arial", 96, FontStyle.Bold);
            document.OutlineText("ABC", textFont, 200f, 400f);

            // Close the page and save the document
            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
