// Title: Paint a path with a visual brush sourced from a canvas containing detailed-grid paths
// Description: Create an XPS document, paint a path with a visual brush sourced from a canvas containing detailed-grid paths, and save XPS output.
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
        // Create a new XPS document with a default page
        var document = new XpsDocument();

        // Create a canvas that will hold the grid lines (visual source)
        XpsCanvas gridCanvas = document.CreateCanvas();

        // Define grid parameters
        float canvasSize = 200f;
        float spacing = 20f;
        float lineThickness = 1f;
        Color gridColor = Color.LightGray;

        // Create a solid color brush for grid lines
        var lineBrush = document.CreateSolidColorBrush(gridColor);

        // Add vertical grid lines
        for (float x = 0; x <= canvasSize; x += spacing)
        {
            var vertRect = new RectangleF(x, 0, lineThickness, canvasSize);
            var vertGeom = document.Utils.CreateRectangle(vertRect);
            var vertPath = gridCanvas.AddPath(vertGeom);
            vertPath.Fill = lineBrush;
        }

        // Add horizontal grid lines
        for (float y = 0; y <= canvasSize; y += spacing)
        {
            var horizRect = new RectangleF(0, y, canvasSize, lineThickness);
            var horizGeom = document.Utils.CreateRectangle(horizRect);
            var horizPath = gridCanvas.AddPath(horizGeom);
            horizPath.Fill = lineBrush;
        }

        // Create a visual brush using the grid canvas
        var sourceRect = new RectangleF(0, 0, canvasSize, canvasSize);
        var viewboxRect = new RectangleF(0, 0, canvasSize, canvasSize);
        var visualBrush = document.CreateVisualBrush(gridCanvas, sourceRect, viewboxRect);

        // Create a larger rectangle on the page and fill it with the visual brush
        var bigRect = new RectangleF(0, 0, canvasSize, canvasSize);
        var bigGeom = document.Utils.CreateRectangle(bigRect);
        var bigPath = document.AddPath(bigGeom);
        bigPath.Fill = visualBrush;

        // Save the XPS document
        string outputPath = "output.xps";
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
