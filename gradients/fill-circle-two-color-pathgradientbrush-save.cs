// Title: Fill a circle with a two‑color PathGradientBrush
// Description: Generate a PsDocument, fill a circle with a two‑color PathGradientBrush, then save.
// Category: Gradients
// Tags: aspose-page, dotnet, csharp, gradients
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-gradient/
// Source: https://docs.aspose.com/page/net/ps/working-with-transparency/
// Verified: compiled and executed successfully (licensed)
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
        string outputPath = "circle.ps";
        using (FileStream outStream = new FileStream(outputPath, FileMode.Create))
        {
            PsSaveOptions saveOptions = new PsSaveOptions();
            PsDocument document = new PsDocument(outStream, saveOptions, false);

            // Circle parameters
            float offsetX = 100f;
            float offsetY = 100f;
            float radius = 100f;
            float diameter = radius * 2f;

            // Create a graphics path for the circle
            RectangleF circleBounds = new RectangleF(offsetX, offsetY, diameter, diameter);
            GraphicsPath circlePath = new GraphicsPath();
            circlePath.AddEllipse(circleBounds);

            // Create a rectangle for the brush bounds (origin at 0,0)
            GraphicsPath brushRect = new GraphicsPath();
            brushRect.AddRectangle(new RectangleF(0, 0, diameter, diameter));

            // Create a two‑color PathGradientBrush
            PathGradientBrush brush = new PathGradientBrush(brushRect);
            ColorBlend blend = new ColorBlend();
            blend.Colors = new Color[] { Color.Red, Color.Blue };
            blend.Positions = new float[] { 0f, 1f };
            brush.InterpolationColors = blend;

            // Transform brush to position it over the circle
            Matrix brushTransform = new Matrix(diameter, 0, 0, diameter, offsetX, offsetY);
            brush.Transform = brushTransform;

            // Fill the circle with the gradient
            document.SetPaint(brush);
            document.Fill(circlePath);

            // Finish page and save
            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {Path.GetFullPath("circle.ps")}");
    }
}
