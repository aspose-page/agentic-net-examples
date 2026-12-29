// Title: Set paint in the current graphics state after clipping
// Description: Set paint in the current graphics state after clipping, draw a gradient‑filled rectangle, and save the PS document.
// Category: Clipping
// Tags: aspose-page, dotnet, csharp, clipping, gradient
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-clips/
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
        string outputPath = "ClippingGradient_outPS.ps";
        using (Stream outStream = new FileStream(outputPath, FileMode.Create))
        {
            PsSaveOptions options = new PsSaveOptions();
            PsDocument document = new PsDocument(outStream, options, false);

            // Rectangle to fill
            GraphicsPath rectPath = new GraphicsPath();
            rectPath.AddRectangle(new RectangleF(0, 0, 300, 200));

            // Save graphics state
            document.WriteGraphicsSave();

            // Clip with a circle
            GraphicsPath circlePath = new GraphicsPath();
            circlePath.AddEllipse(new RectangleF(50, 0, 200, 200));
            document.Clip(circlePath);

            // Gradient brush
            LinearGradientBrush gradientBrush = new LinearGradientBrush(
                new RectangleF(0, 0, 300, 200),
                Color.FromArgb(150, 0, 0, 255),
                Color.FromArgb(50, 255, 0, 0),
                LinearGradientMode.Horizontal);

            // Set paint and fill (clipped)
            document.SetPaint(gradientBrush);
            document.Fill(rectPath);

            // Restore graphics state (remove clipping)
            document.WriteGraphicsRestore();

            // Outline rectangle without clipping
            using (Pen outlinePen = new Pen(Color.Black, 2))
            {
                document.SetStroke(outlinePen);
                document.Draw(rectPath);
            }

            // Close page and save
            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
