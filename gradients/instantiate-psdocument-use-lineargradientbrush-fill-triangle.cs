// Title: Instantiate a PsDocument
// Description: Instantiate a PsDocument, use a LinearGradientBrush to fill a triangle, then save.
// Category: Gradients
// Tags: aspose-page, dotnet, csharp, gradients
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-transparency/
// Source: https://docs.aspose.com/page/net/ps/working-with-gradient/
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
        string outputPath = "triangle.ps";

        // Create save options (default A4 size)
        PsSaveOptions options = new PsSaveOptions();

        // Create output stream for the PostScript document
        using (FileStream outPsStream = new FileStream(outputPath, FileMode.Create))
        {
            // Create a new 1-page PS Document
            PsDocument document = new PsDocument(outPsStream, options, false);

            // Define a triangle path
            GraphicsPath triangle = new GraphicsPath();
            triangle.AddPolygon(new PointF[]
            {
                new PointF(100f, 100f),
                new PointF(300f, 100f),
                new PointF(200f, 300f)
            });

            // Create a linear gradient brush covering the triangle bounds
            float width = 200f;
            float height = 200f;
            LinearGradientBrush linearBrush = new LinearGradientBrush(
                new RectangleF(0, 0, width, height),
                Color.Red,
                Color.Blue,
                0f);

            // Transform the brush to align with the triangle position
            Matrix brushTransform = new Matrix(width, 0, 0, height, 100f, 100f);
            linearBrush.Transform = brushTransform;

            // Wrap the System.Drawing brush into Aspose.Page GradientBrush
            GradientBrush gradientBrush = new GradientBrush(linearBrush);
            gradientBrush.WrapMode = WrapMode.Clamp;

            // Set the paint and fill the triangle
            document.SetPaint(gradientBrush);
            document.Fill(triangle);

            // Close the page and save the document
            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
