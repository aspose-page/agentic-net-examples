// Title: Use a PathGradientBrush with six colors to fill a complex path
// Description: Create a PsDocument, use a PathGradientBrush with six colors to fill a complex path, then save.
// Category: Gradients
// Tags: aspose-page, dotnet, csharp, gradients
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
        using (FileStream outStream = new FileStream(outputPath, FileMode.Create))
        {
            PsSaveOptions options = new PsSaveOptions();
            PsDocument document = new PsDocument(outStream, options, false);

            float offsetX = 100f;
            float offsetY = 100f;
            float width = 300f;
            float height = 300f;

            // Define a star-shaped path
            PointF[] starPoints = new PointF[]
            {
                new PointF(offsetX + width / 2f, offsetY),
                new PointF(offsetX + width * 0.6f, offsetY + height * 0.4f),
                new PointF(offsetX + width, offsetY + height * 0.4f),
                new PointF(offsetX + width * 0.7f, offsetY + height * 0.65f),
                new PointF(offsetX + width * 0.8f, offsetY + height),
                new PointF(offsetX + width / 2f, offsetY + height * 0.8f),
                new PointF(offsetX + width * 0.2f, offsetY + height),
                new PointF(offsetX + width * 0.3f, offsetY + height * 0.65f),
                new PointF(offsetX, offsetY + height * 0.4f),
                new PointF(offsetX + width * 0.4f, offsetY + height * 0.4f)
            };
            GraphicsPath path = new GraphicsPath();
            path.AddPolygon(starPoints);

            // Create a PathGradientBrush with six colors
            RectangleF brushRect = new RectangleF(0, 0, width, height);
            GraphicsPath brushPath = new GraphicsPath();
            brushPath.AddRectangle(brushRect);
            PathGradientBrush brush = new PathGradientBrush(brushPath);

            Color[] colors = { Color.Red, Color.Orange, Color.Yellow, Color.Green, Color.Blue, Color.Purple };
            float[] positions = { 0f, 0.2f, 0.4f, 0.6f, 0.8f, 1f };
            ColorBlend blend = new ColorBlend
            {
                Colors = colors,
                Positions = positions
            };
            brush.InterpolationColors = blend;

            Matrix brushTransform = new Matrix(width, 0, 0, height, offsetX, offsetY);
            brush.Transform = brushTransform;

            // Apply brush and fill the shape
            document.SetPaint(brush);
            document.Fill(path);

            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
