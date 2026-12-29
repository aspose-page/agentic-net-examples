// Title: Paint a path with a visual brush sourced from a canvas containing concentric-ring paths
// Description: Create an XPS document, paint a path with a visual brush sourced from a canvas containing concentric-ring paths, and save XPS output.
// Category: Brushes
// Tags: aspose-page, dotnet, csharp, brushes, xps, brush
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/aspose-page-for-net-19-6-release-notes/
// Source: https://docs.aspose.com/page/net/feature-list/
// Source: https://docs.aspose.com/page/net/xps/working-with-visual-brush/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.Drawing;
using Aspose.Page.XPS;
using Aspose.Page.XPS.XpsModel;

class Program
{
    static void Main()
    {
        // Create a new XPS document with a default page
        var document = new XpsDocument();
        document.AddPage();

        // Create a canvas that will serve as the visual source (concentric rings)
        var visualCanvas = document.CreateCanvas();

        // Define center point for the rings
        var center = new PointF(100f, 100f);
        float[] radii = { 20f, 40f, 60f };

        // Add circles to the visual canvas
        foreach (float r in radii)
        {
            var circleGeometry = document.Utils.CreateCircle(center, r);
            var circlePath = visualCanvas.AddPath(circleGeometry);
            var strokeBrush = document.CreateSolidColorBrush(Color.Blue);
            circlePath.Stroke = strokeBrush;
            circlePath.StrokeThickness = 2f;
        }

        // Create a visual brush from the canvas
        var sourceRect = new RectangleF(0f, 0f, 200f, 200f);
        var viewboxRect = new RectangleF(0f, 0f, 200f, 200f);
        var visualBrush = document.CreateVisualBrush(visualCanvas, sourceRect, viewboxRect);

        // Create a rectangle path and fill it with the visual brush
        var rectGeometry = document.Utils.CreateRectangle(new RectangleF(0f, 0f, 200f, 200f));
        var rectPath = document.AddPath(rectGeometry);
        rectPath.Fill = visualBrush;

        // Save the XPS document
        string outputPath = "output.xps";
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
