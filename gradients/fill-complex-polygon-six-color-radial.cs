// Title: Fill a complex polygon with a six‑color radial gradient brush
// Description: Generate a PsDocument, fill a complex polygon with a six‑color radial gradient brush, then save.
// Category: Gradients
// Tags: aspose-page, dotnet, csharp, gradients, gradient, brush
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-gradient/
// Source: https://docs.aspose.com/page/net/ps/working-with-transparency/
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
            PsSaveOptions options = new PsSaveOptions();
            // The third parameter (false) tells the document not to close the stream when disposed.
            PsDocument document = new PsDocument(outPsStream, options, false);

            // Define a 5‑point star polygon.
            PointF[] points = new PointF[]
            {
                new PointF(200, 50),
                new PointF(240, 150),
                new PointF(350, 150),
                new PointF(260, 220),
                new PointF(300, 330),
                new PointF(200, 260),
                new PointF(100, 330),
                new PointF(140, 220),
                new PointF(50, 150),
                new PointF(160, 150)
            };
            System.Drawing.Drawing2D.GraphicsPath star = new System.Drawing.Drawing2D.GraphicsPath();
            star.AddPolygon(points);

            // Create a rectangle that will serve as the bounds for the radial gradient brush.
            float brushWidth = 400f;
            float brushHeight = 400f;
            System.Drawing.Drawing2D.GraphicsPath brushRect = new System.Drawing.Drawing2D.GraphicsPath();
            brushRect.AddRectangle(new RectangleF(0, 0, brushWidth, brushHeight));

            // Create a six‑color radial gradient brush.
            System.Drawing.Drawing2D.PathGradientBrush brush = new System.Drawing.Drawing2D.PathGradientBrush(brushRect);
            Color[] colors = new Color[]
            {
                Color.Red,
                Color.Orange,
                Color.Yellow,
                Color.Green,
                Color.Blue,
                Color.Purple
            };
            float[] positions = new float[] { 0f, 0.2f, 0.4f, 0.6f, 0.8f, 1f };
            System.Drawing.Drawing2D.ColorBlend blend = new System.Drawing.Drawing2D.ColorBlend
            {
                Colors = colors,
                Positions = positions
            };
            brush.InterpolationColors = blend;

            // Position the brush so that its centre aligns with the star.
            System.Drawing.Drawing2D.Matrix brushTransform = new System.Drawing.Drawing2D.Matrix(
                brushWidth, 0,
                0, brushHeight,
                200 - brushWidth / 2,
                200 - brushHeight / 2);
            brush.Transform = brushTransform;

            // Fill the star with the gradient.
            document.SetPaint(brush);
            document.Fill(star);

            // Finish the page and save the document.
            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
