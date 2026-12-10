// Title: Apply a vertical XpsGradientBrush to stacked rectangles
// Description: Create an XpsDocument, apply a vertical XpsGradientBrush to stacked rectangles, then save.
// Category: Gradients
// Tags: aspose-page, dotnet, csharp, gradients
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xps/working-with-gradient/
// Source: https://docs.aspose.com/page/net/ps/working-with-gradient/
// Source: https://docs.aspose.com/page/net/xps/working-with-images/
// Verified: compiled and executed successfully (licensed)
using System;
using System.Collections.Generic;
using System.Drawing;
using Aspose.Page.XPS;
using Aspose.Page.XPS.XpsModel;

class Program
{
    static void Main()
    {
        string outputPath = "vertical_gradient.xps";

        // Create a new XPS document
        var document = new XpsDocument();

        // Add a page to the document
        XpsPage page = document.AddPage();

        // Define gradient stops using the document's factory method
        XpsGradientStop stopRed = document.CreateGradientStop(Color.Red, 0f);
        XpsGradientStop stopBlue = document.CreateGradientStop(Color.Blue, 1f);
        var gradientStops = new List<XpsGradientStop> { stopRed, stopBlue };

        // Create a vertical linear gradient brush (top to bottom)
        var brush = document.CreateLinearGradientBrush(
            gradientStops,
            new PointF(0, 0),
            new PointF(0, 100));

        // Stack three rectangles vertically
        float rectWidth = 200f;
        float rectHeight = 100f;
        float startX = 50f;
        float startY = 50f;
        for (int i = 0; i < 3; i++)
        {
            // Create rectangle geometry
            var rectGeometry = document.Utils.CreateRectangle(
                new RectangleF(startX, startY + i * (rectHeight + 10), rectWidth, rectHeight));

            // Create a path from the geometry and apply the gradient brush
            var rectPath = document.CreatePath(rectGeometry);
            rectPath.Fill = brush;
        }

        // Save the XPS document
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
