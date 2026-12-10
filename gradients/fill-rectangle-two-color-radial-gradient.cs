// Title: Fill a rectangle with a two‑color radial gradient brush
// Description: Create a PsDocument, fill a rectangle with a two‑color radial gradient brush, then save.
// Category: Gradients
// Tags: aspose-page, dotnet, csharp, gradients, gradient, brush
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-gradient/
// Source: https://docs.aspose.com/page/net/ps/working-with-transparency/
// Verified: compiled and executed successfully (licensed)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string outputPath = "radial_gradient.ps";
        using (FileStream outStream = new FileStream(outputPath, FileMode.Create))
        {
            var options = new PsSaveOptions();
            var document = new PsDocument(outStream, options, false);

            float offsetX = 100f;
            float offsetY = 100f;
            float width = 300f;
            float height = 300f;

            var rect = new System.Drawing.RectangleF(offsetX, offsetY, width, height);
            var path = new System.Drawing.Drawing2D.GraphicsPath();
            path.AddRectangle(rect);

            var brushRect = new System.Drawing.Drawing2D.GraphicsPath();
            brushRect.AddRectangle(new System.Drawing.RectangleF(0, 0, width, height));
            var brush = new System.Drawing.Drawing2D.PathGradientBrush(brushRect);

            var colors = new System.Drawing.Color[] { System.Drawing.Color.Red, System.Drawing.Color.Blue };
            var positions = new float[] { 0.0f, 1.0f };
            var blend = new System.Drawing.Drawing2D.ColorBlend
            {
                Colors = colors,
                Positions = positions
            };
            brush.InterpolationColors = blend;

            var transform = new System.Drawing.Drawing2D.Matrix(width, 0, 0, height, offsetX, offsetY);
            brush.Transform = transform;

            document.SetPaint(brush);
            document.Fill(path);
            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {Path.GetFullPath("radial_gradient.ps")}");
    }
}
