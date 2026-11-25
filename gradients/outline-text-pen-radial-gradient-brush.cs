// Title: Outline text using a Pen with a radial gradient brush
// Description: Create a PsDocument, outline text using a Pen with a radial gradient brush, then save.
// Category: Gradients
// Tags: aspose-page, dotnet, csharp, gradients, text, gradient, brush
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-gradient/
// Source: https://docs.aspose.com/page/net/ps/working-with-textures/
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

        using (FileStream outStream = new FileStream(outputPath, FileMode.Create))
        {
            PsSaveOptions options = new PsSaveOptions();
            PsDocument document = new PsDocument(outStream, options, false);

            // Text and font
            string text = "Hello";
            Font font = new Font("Arial", 72, FontStyle.Bold);

            // Gradient brush (radial) using PathGradientBrush
            float width = 300f;
            float height = 200f;
            var brushRect = new RectangleF(0, 0, width, height);
            var brushPath = new System.Drawing.Drawing2D.GraphicsPath();
            brushPath.AddRectangle(brushRect);
            var radialBrush = new System.Drawing.Drawing2D.PathGradientBrush(brushPath);
            radialBrush.CenterColor = Color.Yellow;
            radialBrush.SurroundColors = new Color[] { Color.Red };
            // Position the brush
            var brushTransform = new System.Drawing.Drawing2D.Matrix(width, 0, 0, height, 100, 100);
            radialBrush.Transform = brushTransform;

            // Pen with the radial gradient brush
            Pen gradientPen = new Pen(radialBrush, 5);

            // Set the current stroke to the gradient pen
            document.SetStroke(gradientPen);

            // Outline the text
            document.OutlineText(text, font, 100, 200);

            // Finish page and save
            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
