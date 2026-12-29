// Title: Fill a circle with a two‑color PathGradientBrush
// Description: Generate a PsDocument, fill a circle with a two‑color PathGradientBrush, then save.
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
        string outputPath = "output.ps";

        // Initialize save options
        var saveOptions = new PsSaveOptions();

        // Create an empty PS document with the output path
        var document = new PsDocument(outputPath, saveOptions);

        // Open a page (size can be arbitrary, here 500x500)
        document.OpenPage(500f, 500f);

        // Circle parameters
        float offsetX = 100f;
        float offsetY = 100f;
        float radius = 150f;

        // Create the circle path
        using (var circlePath = new GraphicsPath())
        {
            circlePath.AddEllipse(new RectangleF(offsetX, offsetY, radius * 2, radius * 2));

            // Create a path gradient brush covering the same area
            using (var brushPath = new GraphicsPath())
            {
                brushPath.AddEllipse(new RectangleF(0, 0, radius * 2, radius * 2));
                using (var brush = new PathGradientBrush(brushPath))
                {
                    // Two‑color gradient (red to blue)
                    var blend = new ColorBlend
                    {
                        Colors = new[] { Color.Red, Color.Blue },
                        Positions = new[] { 0f, 1f }
                    };
                    brush.InterpolationColors = blend;

                    // Position the brush over the circle
                    var transform = new Matrix();
                    transform.Translate(offsetX, offsetY);
                    brush.Transform = transform;

                    // Apply brush and fill the circle
                    document.SetPaint(brush);
                    document.Fill(circlePath);
                }
            }
        }

        // Close the page and save the document
        document.ClosePage();
        document.Save();

        Console.WriteLine($"Saved {outputPath}");
    }
}
