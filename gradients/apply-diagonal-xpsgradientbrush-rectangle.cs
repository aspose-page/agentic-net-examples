// Title: Apply a diagonal XpsGradientBrush to a rectangle
// Description: Generate an XpsDocument, apply a diagonal XpsGradientBrush to a rectangle, then save output.
// Category: Gradients
// Tags: aspose-page, dotnet, csharp, gradients
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xps/working-with-gradient/
// Source: https://docs.aspose.com/page/net/ps/working-with-gradient/
// Source: https://docs.aspose.com/page/net/ps/working-with-transparency/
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
        // Create a new XPS document
        var document = new XpsDocument();

        // Add a canvas to the active page
        XpsCanvas canvas = document.AddCanvas();

        // Define rectangle dimensions
        float rectX = 100f;
        float rectY = 100f;
        float rectWidth = 200f;
        float rectHeight = 150f;

        // Create rectangle geometry
        XpsPathGeometry rectGeometry = document.Utils.CreateRectangle(
            new RectangleF(rectX, rectY, rectWidth, rectHeight));

        // Create a path from the geometry
        XpsPath rectPath = document.CreatePath(rectGeometry);

        // Create gradient stops
        XpsGradientStop stop1 = document.CreateGradientStop(Color.Red, 0f);
        XpsGradientStop stop2 = document.CreateGradientStop(Color.Blue, 1f);
        var gradientStops = new List<XpsGradientStop> { stop1, stop2 };

        // Create a diagonal linear gradient brush
        PointF startPoint = new PointF(rectX, rectY);
        PointF endPoint = new PointF(rectX + rectWidth, rectY + rectHeight);
        XpsLinearGradientBrush diagonalBrush = document.CreateLinearGradientBrush(
            gradientStops, startPoint, endPoint);

        // Apply the gradient brush to the rectangle path
        rectPath.Fill = diagonalBrush;

        // Add the rectangle path to the canvas
        canvas.Add(rectPath);

        // Save the XPS document
        string outputPath = "diagonal_gradient.xps";
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
