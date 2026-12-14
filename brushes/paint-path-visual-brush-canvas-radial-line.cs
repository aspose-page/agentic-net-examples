// Title: Paint a path with a visual brush sourced from a canvas containing radial-line paths
// Description: Create an XPS document, paint a path with a visual brush sourced from a canvas containing radial-line paths, and save XPS output.
// Category: Brushes
// Tags: aspose-page, dotnet, csharp, brushes, xps, brush
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/what-is-xps-file/
// Source: https://docs.aspose.com/page/net/ps/working-with-gradient/
// Source: https://docs.aspose.com/page/net/aspose-page-for-net-19-6-release-notes/
// Verified: compiled and executed successfully (licensed)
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

        // Create a canvas that will be used as the visual for the visual brush
        XpsCanvas visualCanvas = document.AddCanvas();

        // Parameters for radial lines (thin circular segments)
        PointF center = new PointF(100f, 100f);
        float radius = 80f;
        float segmentAngle = 5f; // thin slice to look like a line
        Color lineColor = Color.Red;

        // Create a solid color brush for the radial lines
        var lineBrush = document.CreateSolidColorBrush(lineColor);

        // Add several radial segments to the visual canvas
        for (float angle = 0; angle < 360; angle += 30)
        {
            var geometry = document.Utils.CreateCircularSegment(center, radius, angle, segmentAngle);
            var path = visualCanvas.AddPath(geometry);
            path.Fill = lineBrush;
        }

        // Create a visual brush from the visual canvas
        var viewBox = new RectangleF(0, 0, 200, 200);
        var viewPort = new RectangleF(0, 0, 200, 200);
        var visualBrush = document.CreateVisualBrush(visualCanvas, viewBox, viewPort);

        // Add a rectangle to the main page and fill it with the visual brush
        var rectGeometry = document.Utils.CreateRectangle(new RectangleF(50, 50, 200, 200));
        var rectPath = document.AddPath(rectGeometry);
        rectPath.Fill = visualBrush;

        // Save the XPS document
        string outputPath = "output.xps";
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
