// Title: Instantiate a PsDocument
// Description: Instantiate a PsDocument, use a PathGradientBrush with custom colors to fill a star shape, and save.
// Category: Gradients
// Tags: aspose-page, dotnet, csharp, gradients, shape
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-gradient/
// Source: https://docs.aspose.com/page/net/ps/working-with-transparency/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.Drawing;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string outputPath = "star_output.ps";

        // Create a new PostScript document with default options
        PsDocument document = new PsDocument(outputPath, new PsSaveOptions());

        // Open a page (default size)
        document.OpenPage(0, 0);

        // Define star shape points
        float centerX = 150f;
        float centerY = 150f;
        float outerRadius = 100f;
        float innerRadius = 50f;
        PointF[] starPoints = new PointF[10];
        for (int i = 0; i < 10; i++)
        {
            double angleDeg = i * 36.0; // 360/10
            double angleRad = Math.PI * angleDeg / 180.0;
            float radius = (i % 2 == 0) ? outerRadius : innerRadius;
            starPoints[i] = new PointF(
                centerX + radius * (float)Math.Cos(angleRad),
                centerY + radius * (float)Math.Sin(angleRad));
        }

        // Create graphics path for the star
        var starPath = new System.Drawing.Drawing2D.GraphicsPath();
        starPath.AddPolygon(starPoints);

        // Gradient brush bounds
        float offsetX = 50f;
        float offsetY = 50f;
        float width = 200f;
        float height = 200f;

        // Create a rectangle path for the gradient brush bounds
        var brushRect = new System.Drawing.Drawing2D.GraphicsPath();
        brushRect.AddRectangle(new RectangleF(0, 0, width, height));

        // Create PathGradientBrush with custom colors
        var brush = new System.Drawing.Drawing2D.PathGradientBrush(brushRect);
        var blend = new System.Drawing.Drawing2D.ColorBlend
        {
            Colors = new Color[] { Color.Yellow, Color.Orange, Color.Red },
            Positions = new float[] { 0f, 0.5f, 1f }
        };
        brush.InterpolationColors = blend;

        // Apply transform to position the brush over the star
        var brushTransform = new System.Drawing.Drawing2D.Matrix(width, 0, 0, height, offsetX, offsetY);
        brush.Transform = brushTransform;

        // Set the brush as current paint and fill the star
        document.SetPaint(brush);
        document.Fill(starPath);

        // Close the page and save the document
        document.ClosePage();
        document.Save();

        Console.WriteLine($"Saved {outputPath}");
    }
}
