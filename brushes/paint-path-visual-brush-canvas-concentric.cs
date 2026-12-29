// Title: Paint a path with a visual brush sourced from a canvas containing concentric-circle paths
// Description: Create an XPS document, paint a path with a visual brush sourced from a canvas containing concentric-circle paths, and save XPS output.
// Category: Brushes
// Tags: aspose-page, dotnet, csharp, brushes, xps, brush
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/aspose-page-for-net-19-6-release-notes/
// Source: https://docs.aspose.com/page/net/feature-list/
// Source: https://docs.aspose.com/page/net/what-is-xps-file/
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

        // Create a canvas that will hold the concentric circles (visual source)
        var visualCanvas = document.AddCanvas();

        // Center point for circles
        var center = new PointF(200f, 200f);

        // Create three concentric circles
        float[] radii = { 50f, 100f, 150f };
        foreach (float radius in radii)
        {
            var circleGeometry = document.Utils.CreateCircle(center, radius);
            var circlePath = visualCanvas.AddPath(circleGeometry);
            circlePath.Fill = document.CreateSolidColorBrush(Color.LightGray);
            circlePath.Stroke = document.CreateSolidColorBrush(Color.Black);
            circlePath.StrokeThickness = 1f;
        }

        // Define the area that the visual brush will use
        var sourceRect = new RectangleF(0f, 0f, 400f, 400f);
        var viewboxRect = sourceRect;

        // Create a visual brush using the canvas with circles
        var visualBrush = document.CreateVisualBrush(visualCanvas, sourceRect, viewboxRect);

        // Create a rectangle that will be filled with the visual brush
        var rectGeometry = document.Utils.CreateRectangle(new RectangleF(0f, 0f, 400f, 400f));
        var rectPath = document.AddPath(rectGeometry);
        rectPath.Fill = visualBrush;
        rectPath.Stroke = document.CreateSolidColorBrush(Color.Black);
        rectPath.StrokeThickness = 1f;

        // Save the XPS document
        string outputPath = "output.xps";
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
