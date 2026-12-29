// Title: Set gradient brush as stroke
// Description: Create a PsDocument, set gradient brush as stroke, draw a polyline, and save.
// Category: Gradients
// Tags: aspose-page, dotnet, csharp, gradients, gradient, brush
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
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
        string outputPath = "gradient_polyline.ps";

        // Create save options (default A4 size)
        PsSaveOptions options = new PsSaveOptions();

        // Create output stream for the PS document
        using (FileStream outPsStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
        {
            // Create a single-page PS document
            PsDocument document = new PsDocument(outPsStream, options, false);

            // Define polyline points
            PointF[] points = new PointF[]
            {
                new PointF(100, 100),
                new PointF(200, 150),
                new PointF(300, 80),
                new PointF(400, 200),
                new PointF(500, 120)
            };

            // Create a graphics path for the polyline
            GraphicsPath path = new GraphicsPath();
            path.AddLines(points);

            // Determine bounding rectangle for the brush
            RectangleF bounds = path.GetBounds();

            // Create a linear gradient brush covering the bounds
            LinearGradientBrush gradientBrush = new LinearGradientBrush(
                new RectangleF(0, 0, bounds.Width, bounds.Height),
                Color.FromArgb(255, 255, 0, 0),   // start color (red)
                Color.FromArgb(255, 0, 0, 255),   // end color (blue)
                0f);

            // Transform the brush to align with the polyline position
            Matrix brushTransform = new Matrix(bounds.Width, 0, 0, bounds.Height, bounds.X, bounds.Y);
            gradientBrush.Transform = brushTransform;

            // Create a pen with the gradient brush
            Pen gradientPen = new Pen(gradientBrush, 3);

            // Set the pen as the current stroke
            document.SetStroke(gradientPen);

            // Draw the polyline using the current stroke
            document.Draw(path);

            // Close the page and save the document
            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
