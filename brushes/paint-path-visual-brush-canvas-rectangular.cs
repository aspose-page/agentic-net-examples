// Title: Paint a path with a visual brush sourced from a canvas containing rectangular-grid paths
// Description: Create an XPS document, paint a path with a visual brush sourced from a canvas containing rectangular-grid paths, and save XPS output.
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
        var page = document.AddPage(true);
        page.Width = 600f;
        page.Height = 800f;

        // Create a canvas that will hold the grid of small rectangles
        var gridCanvas = document.CreateCanvas();

        // Build a simple rectangular grid (5x5)
        int rows = 5;
        int cols = 5;
        float cellSize = 20f;
        float padding = 1f;

        for (int i = 0; i < cols; i++)
        {
            for (int j = 0; j < rows; j++)
            {
                var rect = new RectangleF(i * cellSize + padding, j * cellSize + padding, cellSize - 2 * padding, cellSize - 2 * padding);
                var geom = document.Utils.CreateRectangle(rect);
                var path = gridCanvas.AddPath(geom);
                path.Stroke = document.CreateSolidColorBrush(Color.LightGray);
                path.StrokeThickness = 0.5f;
            }
        }

        // Create a visual brush that uses the grid canvas as its visual source
        var viewBox = new RectangleF(0, 0, cols * cellSize, rows * cellSize);
        var viewport = new RectangleF(0, 0, cols * cellSize, rows * cellSize);
        var visualBrush = document.CreateVisualBrush(gridCanvas, viewBox, viewport);

        // Create a larger rectangle on the main page and fill it with the visual brush
        var bigRect = new RectangleF(100, 100, 300, 300);
        var bigGeom = document.Utils.CreateRectangle(bigRect);
        var bigPath = document.AddPath(bigGeom);
        bigPath.Fill = visualBrush;
        bigPath.Stroke = document.CreateSolidColorBrush(Color.Black);
        bigPath.StrokeThickness = 1f;

        // Save the XPS document
        string outputPath = "output.xps";
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
