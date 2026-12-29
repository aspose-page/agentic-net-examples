// Title: Fill a rectangle using a six‑color radial PathGradientBrush
// Description: Create a PsDocument, fill a rectangle using a six‑color radial PathGradientBrush, and save.
// Category: Gradients
// Tags: aspose-page, dotnet, csharp, gradients
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-gradient/
// Source: https://docs.aspose.com/page/net/ps/working-with-transparency/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string outputPath = "RadialGradient6_outPS.ps";

        // Create a new PS document with default save options
        PsDocument document = new PsDocument(outputPath, new PsSaveOptions());

        float offsetX = 100f;
        float offsetY = 100f;
        float width = 300f;
        float height = 300f;

        // Rectangle path to fill
        GraphicsPath rectPath = new GraphicsPath();
        rectPath.AddRectangle(new RectangleF(offsetX, offsetY, width, height));

        // Six‑color gradient definition
        Color[] colors = {
            Color.Red,
            Color.Orange,
            Color.Yellow,
            Color.Green,
            Color.Blue,
            Color.Purple
        };
        float[] positions = { 0f, 0.2f, 0.4f, 0.6f, 0.8f, 1f };
        ColorBlend blend = new ColorBlend
        {
            Colors = colors,
            Positions = positions
        };

        // Brush bounds (origin at 0,0)
        GraphicsPath brushRect = new GraphicsPath();
        brushRect.AddRectangle(new RectangleF(0, 0, width, height));

        // Path gradient brush with six colors
        PathGradientBrush brush = new PathGradientBrush(brushRect);
        brush.InterpolationColors = blend;

        // Transform brush to position it over the target rectangle
        Matrix transform = new Matrix(width, 0, 0, height, offsetX, offsetY);
        brush.Transform = transform;

        // Open a page (size large enough for the rectangle)
        document.OpenPage(width + offsetX * 2, height + offsetY * 2);

        // Apply brush and fill the rectangle
        document.SetPaint(brush);
        document.Fill(rectPath);

        // Close page and save the document
        document.ClosePage();
        document.Save();

        Console.WriteLine($"Saved {outputPath}");
    }
}
