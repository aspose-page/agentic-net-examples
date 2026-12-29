// Title: Fill a complex polygon with a six‑color radial gradient brush
// Description: Generate a PsDocument, fill a complex polygon with a six‑color radial gradient brush, then save.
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
using System.Drawing.Drawing2D;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string outputPath = "output.ps";
        PsSaveOptions options = new PsSaveOptions();

        using (FileStream outStream = new FileStream(outputPath, FileMode.Create))
        {
            PsDocument document = new PsDocument(outStream, options, false);

            // Define a complex polygon (star-like shape)
            PointF[] points = new PointF[]
            {
                new PointF(100, 50),
                new PointF(150, 150),
                new PointF(250, 150),
                new PointF(175, 225),
                new PointF(200, 350),
                new PointF(100, 275),
                new PointF(0, 350),
                new PointF(25, 225),
                new PointF(-50, 150),
                new PointF(50, 150)
            };
            GraphicsPath polygonPath = new GraphicsPath();
            polygonPath.AddPolygon(points);

            // Create a radial (path) gradient brush with six colors
            PathGradientBrush brush = new PathGradientBrush(polygonPath);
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
            ColorBlend blend = new ColorBlend();
            blend.Colors = colors;
            blend.Positions = positions;
            brush.InterpolationColors = blend;

            // Apply the brush and fill the polygon
            document.SetPaint(brush);
            document.Fill(polygonPath);

            // Finish page and save
            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
