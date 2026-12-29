// Title: Paint a path with a visual brush sourced from a canvas containing zigzag paths
// Description: Create an XPS document, paint a path with a visual brush sourced from a canvas containing zigzag paths, and save XPS output.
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
        // Create a new XPS document and add a default page
        var document = new XpsDocument();
        document.AddPage();

        // Create a canvas that will hold the zigzag pattern
        XpsCanvas visualCanvas = document.CreateCanvas();

        // Define points for the zigzag
        PointF[] points = new PointF[]
        {
            new PointF(0, 0),
            new PointF(20, 20),
            new PointF(40, 0),
            new PointF(60, 20),
            new PointF(80, 0)
        };

        // Create a path figure starting at (0,0)
        XpsPathFigure figure = document.CreatePathFigure(new PointF(0, 0), false);

        // Create a polyline segment with the points
        XpsPolyLineSegment polyLine = document.CreatePolyLineSegment(points, true);

        // Add the segment to the figure
        figure.Segments.Add(polyLine);

        // Create a path geometry and add the figure to it
        XpsPathGeometry zigzagGeometry = document.CreatePathGeometry(string.Empty);
        zigzagGeometry.Add(figure);

        // Add the zigzag path to the visual canvas
        XpsPath zigzagPath = visualCanvas.AddPath(zigzagGeometry);
        zigzagPath.Stroke = document.CreateSolidColorBrush(Color.Black);
        zigzagPath.StrokeThickness = 2;

        // Create a visual brush from the canvas
        var sourceRect = new RectangleF(0, 0, 100, 100);
        var visualBrush = document.CreateVisualBrush(visualCanvas, sourceRect, sourceRect);

        // Create a rectangle geometry and path that will be filled with the visual brush
        XpsPathGeometry rectGeometry = document.Utils.CreateRectangle(new RectangleF(0, 0, 200, 200));
        XpsPath rectPath = document.CreatePath(rectGeometry);
        rectPath.Fill = visualBrush;

        // Add the rectangle path to the active page
        document.Add(rectPath);

        // Save the XPS document
        string outputPath = "output.xps";
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
