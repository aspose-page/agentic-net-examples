// Title: Fill a rectangle with a two‑color radial gradient brush
// Description: Create a PsDocument, fill a rectangle with a two‑color radial gradient brush, then save.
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
        string outputPath = "radial_gradient.ps";
        PsSaveOptions options = new PsSaveOptions();

        // Create a PostScript document that will be saved to the specified file
        PsDocument document = new PsDocument(outputPath, options);

        // Define page size
        float pageWidth = 600f;
        float pageHeight = 800f;
        document.OpenPage(pageWidth, pageHeight);

        // Rectangle parameters
        float offsetX = 150f;
        float offsetY = 200f;
        float rectWidth = 300f;
        float rectHeight = 300f;

        // Create the rectangle path to be filled
        GraphicsPath rectPath = new GraphicsPath();
        rectPath.AddRectangle(new RectangleF(offsetX, offsetY, rectWidth, rectHeight));

        // Create a brush rectangle (origin at 0,0) for the radial gradient
        GraphicsPath brushRect = new GraphicsPath();
        brushRect.AddRectangle(new RectangleF(0, 0, rectWidth, rectHeight));

        // Create a PathGradientBrush (radial gradient) with two colors
        PathGradientBrush brush = new PathGradientBrush(brushRect);
        Color[] colors = { Color.Red, Color.Blue };
        float[] positions = { 0.0f, 1.0f };
        ColorBlend blend = new ColorBlend();
        blend.Colors = colors;
        blend.Positions = positions;
        brush.InterpolationColors = blend;

        // Transform the brush to position it over the rectangle
        Matrix brushTransform = new Matrix(rectWidth, 0, 0, rectHeight, offsetX, offsetY);
        brush.Transform = brushTransform;

        // Set the brush as the current paint and fill the rectangle
        document.SetPaint(brush);
        document.Fill(rectPath);

        // Close the page and save the document
        document.ClosePage();
        document.Save();

        Console.WriteLine($"Saved {outputPath}");
    }
}
