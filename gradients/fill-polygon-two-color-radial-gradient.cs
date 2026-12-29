// Title: Fill a polygon with a two‑color radial gradient brush
// Description: Create a PsDocument, fill a polygon with a two‑color radial gradient brush, then save.
// Category: Gradients
// Tags: aspose-page, dotnet, csharp, gradients, gradient, brush
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-gradient/
// Source: https://docs.aspose.com/page/net/ps/working-with-transparency/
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
        var options = new PsSaveOptions();

        using (FileStream outStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
        {
            // Create a new 1‑page PS document
            var document = new PsDocument(outStream, options, false);

            // Define a triangle
            PointF[] points = new PointF[]
            {
                new PointF(100f, 100f),
                new PointF(300f, 100f),
                new PointF(200f, 300f)
            };
            var triangle = new System.Drawing.Drawing2D.GraphicsPath();
            triangle.AddPolygon(points);

            // Get bounds of the triangle
            RectangleF bounds = triangle.GetBounds();

            // Create a rectangle path for the gradient brush
            var brushRect = new System.Drawing.Drawing2D.GraphicsPath();
            brushRect.AddRectangle(new RectangleF(0, 0, bounds.Width, bounds.Height));

            // Create a two‑color radial gradient brush
            var brush = new System.Drawing.Drawing2D.PathGradientBrush(brushRect);
            var blend = new System.Drawing.Drawing2D.ColorBlend
            {
                Colors = new Color[] { Color.Red, Color.Blue },
                Positions = new float[] { 0f, 1f }
            };
            brush.InterpolationColors = blend;

            // Transform the brush to match the triangle position and size
            var brushTransform = new System.Drawing.Drawing2D.Matrix(bounds.Width, 0, 0, bounds.Height, bounds.X, bounds.Y);
            brush.Transform = brushTransform;

            // Set the brush as current paint and fill the triangle
            document.SetPaint(brush);
            document.Fill(triangle);

            // Close the page and save the document
            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
