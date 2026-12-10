// Title: Paint a path with a visual brush sourced from a canvas containing lattice-grid paths
// Description: Create an XPS document, paint a path with a visual brush sourced from a canvas containing lattice-grid paths, and save XPS output.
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
        // Create a new XPS document (default page is created)
        var document = new XpsDocument();

        // Add a canvas that will hold the grid (visual source)
        XpsCanvas gridCanvas = document.AddCanvas();

        // Define grid parameters
        float cellSize = 20f;
        int cells = 5;
        float gridSize = cellSize * cells;

        // Create thin black stroke brush for grid lines
        var blackBrush = document.CreateSolidColorBrush(Color.Black);
        float lineThickness = 0.5f;

        // Add rectangle outlines to form a lattice grid
        for (int i = 0; i <= cells; i++)
        {
            // Horizontal lines
            var hRect = document.Utils.CreateRectangle(new RectangleF(0, i * cellSize, gridSize, lineThickness));
            var hPath = gridCanvas.AddPath(hRect);
            hPath.Fill = null;
            hPath.Stroke = blackBrush;
            hPath.StrokeThickness = lineThickness;

            // Vertical lines
            var vRect = document.Utils.CreateRectangle(new RectangleF(i * cellSize, 0, lineThickness, gridSize));
            var vPath = gridCanvas.AddPath(vRect);
            vPath.Fill = null;
            vPath.Stroke = blackBrush;
            vPath.StrokeThickness = lineThickness;
        }

        // Create a visual brush using the grid canvas
        var sourceRect = new RectangleF(0, 0, gridSize, gridSize);
        var viewPortRect = new RectangleF(0, 0, gridSize, gridSize);
        var visualBrush = document.CreateVisualBrush(gridCanvas, sourceRect, viewPortRect);

        // Add another canvas to the page for the final shape
        XpsCanvas mainCanvas = document.AddCanvas();

        // Create a larger rectangle that will be filled with the visual brush
        var bigRect = document.Utils.CreateRectangle(new RectangleF(0, 0, 200, 200));
        var bigPath = mainCanvas.AddPath(bigRect);
        bigPath.Fill = visualBrush;
        bigPath.Stroke = document.CreateSolidColorBrush(Color.Blue);
        bigPath.StrokeThickness = 1f;

        // Save the XPS document
        string outputPath = "output.xps";
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
