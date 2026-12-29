// Title: Apply a six‑color radial gradient brush to an ellipse
// Description: Generate a PsDocument, apply a six‑color radial gradient brush to an ellipse, and save.
// Category: Gradients
// Tags: aspose-page, dotnet, csharp, gradients, gradient, brush
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-gradient/
// Verified: compiled and executed successfully (evaluation)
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

            float offsetX = 100f;
            float offsetY = 100f;
            float width = 300f;
            float height = 300f;

            // Create ellipse path
            var ellipsePath = new System.Drawing.Drawing2D.GraphicsPath();
            ellipsePath.AddEllipse(new RectangleF(offsetX, offsetY, width, height));

            // Define six colors for the radial gradient
            Color[] colors = {
                Color.Red,
                Color.Orange,
                Color.Yellow,
                Color.Green,
                Color.Blue,
                Color.Purple
            };
            float[] positions = { 0f, 0.2f, 0.4f, 0.6f, 0.8f, 1f };
            var blend = new System.Drawing.Drawing2D.ColorBlend
            {
                Colors = colors,
                Positions = positions
            };

            // Brush bounds rectangle
            var brushRect = new System.Drawing.Drawing2D.GraphicsPath();
            brushRect.AddRectangle(new RectangleF(0, 0, width, height));

            // Create radial (path) gradient brush
            var brush = new System.Drawing.Drawing2D.PathGradientBrush(brushRect);
            brush.InterpolationColors = blend;

            // Transform brush to position and size of ellipse
            var brushTransform = new System.Drawing.Drawing2D.Matrix(width, 0, 0, height, offsetX, offsetY);
            brush.Transform = brushTransform;

            // Apply brush and fill ellipse
            document.SetPaint(brush);
            document.Fill(ellipsePath);

            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
