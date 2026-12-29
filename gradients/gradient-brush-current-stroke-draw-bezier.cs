// Title: Set gradient brush as current stroke
// Description: Create a PsDocument, set gradient brush as current stroke, draw a bezier curve, and save.
// Category: Gradients
// Tags: aspose-page, dotnet, csharp, gradients, gradient, brush
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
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
        string outputPath = "gradient_bezier.eps";

        // Create save options (default A4 size)
        PsSaveOptions options = new PsSaveOptions();

        // Create output stream for the PS document
        using (FileStream outStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
        {
            // Initialize a one‑page PS document
            PsDocument document = new PsDocument(outStream, options, false);

            // Define a Bezier curve
            GraphicsPath bezierPath = new GraphicsPath();
            // start point (100,300), control points (150,100) and (350,500), end point (400,300)
            bezierPath.AddBezier(100f, 300f, 150f, 100f, 350f, 500f, 400f, 300f);

            // Create a linear gradient brush for the stroke
            LinearGradientBrush gradientBrush = new LinearGradientBrush(
                new PointF(100f, 300f), new PointF(400f, 300f),
                Color.Red, Color.Blue);

            // Create a pen with the gradient brush
            Pen gradientPen = new Pen(gradientBrush, 5f);

            // Set the gradient pen as current stroke
            document.SetStroke(gradientPen);

            // Draw the Bezier curve using the current stroke
            document.Draw(bezierPath);

            // Close the page and save the document
            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
