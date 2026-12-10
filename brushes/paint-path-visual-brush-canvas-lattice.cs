// Title: Paint a path with a visual brush sourced from a canvas containing lattice paths
// Description: Create an XPS document, paint a path with a visual brush sourced from a canvas containing lattice paths, and save XPS output.
// Category: Brushes
// Tags: aspose-page, dotnet, csharp, brushes, xps, brush
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/aspose-page-for-net-19-6-release-notes/
// Source: https://docs.aspose.com/page/net/feature-list/
// Source: https://docs.aspose.com/page/net/xps/working-with-visual-brush/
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

        // Create a canvas that will hold the lattice (grid) paths
        XpsCanvas visualCanvas = document.AddCanvas();

        // Define grid parameters
        int gridSize = 100;
        int step = 20;

        // Add vertical lines as thin rectangles
        for (int x = 0; x <= gridSize; x += step)
        {
            var vertRect = new RectangleF(x, 0, 1, gridSize);
            var vertGeom = document.Utils.CreateRectangle(vertRect);
            var vertPath = visualCanvas.AddPath(vertGeom);
            vertPath.Fill = document.CreateSolidColorBrush(Color.LightGray);
        }

        // Add horizontal lines as thin rectangles
        for (int y = 0; y <= gridSize; y += step)
        {
            var horizRect = new RectangleF(0, y, gridSize, 1);
            var horizGeom = document.Utils.CreateRectangle(horizRect);
            var horizPath = visualCanvas.AddPath(horizGeom);
            horizPath.Fill = document.CreateSolidColorBrush(Color.LightGray);
        }

        // Create a visual brush from the canvas containing the grid
        var brushRect = new RectangleF(0, 0, gridSize, gridSize);
        XpsVisualBrush visualBrush = document.CreateVisualBrush(visualCanvas, brushRect, brushRect);

        // Create a main canvas to hold the shape that will be painted with the visual brush
        XpsCanvas mainCanvas = document.AddCanvas();

        // Define a rectangle shape
        var shapeRect = new RectangleF(0, 0, 200, 200);
        var shapeGeom = document.Utils.CreateRectangle(shapeRect);
        XpsPath shapePath = mainCanvas.AddPath(shapeGeom);
        shapePath.Fill = visualBrush;
        shapePath.Stroke = document.CreateSolidColorBrush(Color.Black);
        shapePath.StrokeThickness = 2f;

        // Save the XPS document
        string outputPath = "output.xps";
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
