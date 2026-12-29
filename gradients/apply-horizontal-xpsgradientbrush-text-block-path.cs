// Title: Apply a horizontal XpsGradientBrush to a text block path
// Description: Create an XpsDocument, apply a horizontal XpsGradientBrush to a text block path, then save.
// Category: Gradients
// Tags: aspose-page, dotnet, csharp, gradients, text
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xps/working-with-gradient/
// Source: https://docs.aspose.com/page/net/ps/working-with-gradient/
// Source: https://docs.aspose.com/page/net/xps/working-with-text/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.Collections.Generic;
using System.Drawing;
using Aspose.Page.XPS;
using Aspose.Page.XPS.XpsModel;

class Program
{
    static void Main()
    {
        string outputPath = "output.xps";

        using (var document = new XpsDocument())
        {
            // Ensure a page exists
            document.AddPage();

            // Create a canvas on the active page
            XpsCanvas canvas = document.AddCanvas();

            // Create a font
            XpsFont font = document.CreateFont("Arial", FontStyle.Regular);

            // Define gradient stops
            var stops = new List<XpsGradientStop>
            {
                document.CreateGradientStop(Color.Red, 0f),
                document.CreateGradientStop(Color.Blue, 1f)
            };

            // Create a horizontal linear gradient brush (left to right)
            var gradientBrush = document.CreateLinearGradientBrush(stops, new PointF(0, 0), new PointF(200, 0));

            // Create glyphs (text) and apply the gradient brush as fill
            XpsGlyphs glyphs = document.CreateGlyphs(font, 48f, 0f, 0f, "Hello, XPS!");
            glyphs.Fill = gradientBrush;

            // Add the glyphs to the canvas
            canvas.Add(glyphs);

            // Save the XPS document
            document.Save(outputPath);
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
