// Title: Set gradient brush as stroke
// Description: Generate a PsDocument, set gradient brush as stroke, draw a rectangle border, and save.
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
        string outputPath = "gradient_rectangle.ps";
        using (FileStream outStream = new FileStream(outputPath, FileMode.Create))
        {
            PsSaveOptions options = new PsSaveOptions();
            PsDocument document = new PsDocument(outStream, options, false);

            float offsetX = 100f;
            float offsetY = 100f;
            float width = 300f;
            float height = 200f;

            GraphicsPath path = new GraphicsPath();
            path.AddRectangle(new RectangleF(offsetX, offsetY, width, height));

            LinearGradientBrush brush = new LinearGradientBrush(
                new RectangleF(0, 0, width, height),
                Color.Red,
                Color.Blue,
                0f);

            Matrix brushTransform = new Matrix(width, 0, 0, height, offsetX, offsetY);
            brush.Transform = brushTransform;

            Pen pen = new Pen(brush, 5f);
            document.SetStroke(pen);
            document.Draw(path);

            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
