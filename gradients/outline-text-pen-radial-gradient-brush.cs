// Title: Outline text using a Pen with a radial gradient brush
// Description: Create a PsDocument, outline text using a Pen with a radial gradient brush, then save.
// Category: Gradients
// Tags: aspose-page, dotnet, csharp, gradients, text, gradient, brush
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-gradient/
// Source: https://docs.aspose.com/page/net/ps/working-with-textures/
// Source: https://docs.aspose.com/page/net/ps/working-with-hatch-patterns/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string outputPath = "RadialGradientOutline.ps";
        using (Stream outPsStream = new FileStream(outputPath, FileMode.Create))
        {
            PsSaveOptions options = new PsSaveOptions();
            PsDocument document = new PsDocument(outPsStream, options, false);

            // Define gradient area
            float offsetX = 150f;
            float offsetY = 200f;
            float width = 300f;
            float height = 300f;
            RectangleF bounds = new RectangleF(offsetX, offsetY, width, height);

            // Create a path for the gradient brush bounds
            GraphicsPath brushPath = new GraphicsPath();
            brushPath.AddRectangle(new RectangleF(0, 0, width, height));

            // Create radial (path) gradient brush
            PathGradientBrush radialBrush = new PathGradientBrush(brushPath);
            Color[] colors = { Color.Yellow, Color.Orange, Color.Red };
            float[] positions = { 0f, 0.5f, 1f };
            ColorBlend blend = new ColorBlend();
            blend.Colors = colors;
            blend.Positions = positions;
            radialBrush.InterpolationColors = blend;

            // Transform brush to desired location
            Matrix brushTransform = new Matrix(width, 0, 0, height, offsetX, offsetY);
            radialBrush.Transform = brushTransform;

            // Create pen with the radial gradient brush
            Pen gradientPen = new Pen(radialBrush, 4f);

            // Set stroke (optional, not required when using overload with pen)
            document.SetStroke(gradientPen);

            // Create font
            Font font = new Font("Arial", 72, FontStyle.Bold);

            // Outline text using the gradient pen
            document.OutlineText("ASP.NET", font, 180f, 350f, gradientPen);

            // Close page and save
            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {Path.GetFullPath("RadialGradientOutline.ps")}");
    }
}
