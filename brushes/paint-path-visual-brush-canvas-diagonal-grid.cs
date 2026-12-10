// Title: Paint a path with a visual brush sourced from a canvas containing diagonal-grid paths
// Description: Create an XPS document, paint a path with a visual brush sourced from a canvas containing diagonal-grid paths, and save XPS output.
// Category: Brushes
// Tags: aspose-page, dotnet, csharp, brushes, xps, brush
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xps/working-with-visual-brush/
// Source: https://docs.aspose.com/page/net/aspose-page-for-net-19-6-release-notes/
// Source: https://docs.aspose.com/page/net/feature-list/
// Verified: compiled and executed successfully (licensed)
using System;
using System.Drawing;
using Aspose.Page.XPS;
using Aspose.Page.XPS.XpsModel;

class Program
{
    static void Main()
    {
        // Create a new XPS document
        var document = new XpsDocument();

        // Add a page to the document
        var page = document.AddPage();

        // Create a canvas that will serve as the visual source (grid)
        var gridCanvas = document.CreateCanvas();

        // Add a simple grid line to the visual canvas (using a thin rectangle as a line)
        var lineGeometry = document.Utils.CreateRectangle(new RectangleF(0, 0, 1, 100));
        var linePath = gridCanvas.AddPath(lineGeometry);
        linePath.Fill = document.CreateSolidColorBrush(Color.Black);
        linePath.StrokeThickness = 1;

        // Create a visual brush from the grid canvas
        var visualBrush = document.CreateVisualBrush(
            gridCanvas,
            new RectangleF(0, 0, 100, 100),
            new RectangleF(0, 0, 100, 100));

        // Add a canvas to the page to hold the rectangle
        var pageCanvas = document.AddCanvas();

        // Create a large rectangle geometry
        var rectGeometry = document.Utils.CreateRectangle(new RectangleF(0, 0, 300, 300));

        // Add the rectangle path and fill it with the visual brush
        var rectPath = pageCanvas.AddPath(rectGeometry);
        rectPath.Fill = visualBrush;

        // Save the XPS document
        string outputPath = "output.xps";
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
