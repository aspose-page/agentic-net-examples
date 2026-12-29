// Title: Simulate semi‑transparent shading on a vector ellipse using pseudo‑transparency
// Description: Create a PS document, simulate semi‑transparent shading on a vector ellipse using pseudo‑transparency, close the page, and save the PS file.
// Category: Transparency
// Tags: aspose-page, dotnet, csharp, transparency, page
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-transparency/
// Source: https://docs.aspose.com/page/net/ps/working-with-images/
// Source: https://docs.aspose.com/page/net/ps/working-with-shapes/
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

        // Create save options with a light gray background to see the effect
        PsSaveOptions options = new PsSaveOptions();
        options.BackgroundColor = Aspose.Page.Drawing.Color.FromArgb(240, 240, 240);

        // Create the PS document (single page)
        using (FileStream outPsStream = new FileStream(outputPath, FileMode.Create))
        {
            PsDocument document = new PsDocument(outPsStream, options, false);

            // Begin graphics state
            document.WriteGraphicsSave();

            // Define an ellipse path
            RectangleF ellipseRect = new RectangleF(100, 100, 200, 150);
            GraphicsPath path = new GraphicsPath();
            path.AddEllipse(ellipseRect);

            // Create a semi‑transparent linear gradient brush
            LinearGradientBrush lgBrush = new LinearGradientBrush(
                new RectangleF(0, 0, ellipseRect.Width, ellipseRect.Height),
                Color.FromArgb(120, 255, 0, 0),   // Red with alpha 120
                Color.FromArgb(120, 0, 0, 255),   // Blue with alpha 120
                0f);

            // Position the brush over the ellipse
            Matrix brushTransform = new Matrix(
                ellipseRect.Width, 0, 0, ellipseRect.Height,
                ellipseRect.X, ellipseRect.Y);
            lgBrush.Transform = brushTransform;

            // Wrap the GDI+ brush into an Aspose gradient brush
            GradientBrush gradientBrush = new GradientBrush(lgBrush);
            gradientBrush.WrapMode = WrapMode.Clamp;

            // Apply the brush and fill the ellipse (pseudo‑transparency)
            document.SetPaint(gradientBrush);
            document.Fill(path);

            // End graphics state
            document.WriteGraphicsRestore();

            // Close the page and save the document
            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
