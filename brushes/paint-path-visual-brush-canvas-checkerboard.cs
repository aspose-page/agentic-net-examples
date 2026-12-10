// Title: Paint a path with a visual brush sourced from a canvas containing checkerboard paths
// Description: Create an XPS document, paint a path with a visual brush sourced from a canvas containing checkerboard paths, and save XPS output.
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
using Aspose.Page.XPS.Presentation.Pdf;

class Program
{
    static void Main()
    {
        // Create a new XPS document with a default page
        var document = new XpsDocument();
        var page = document.AddPage();

        // Parameters for checkerboard
        int squareSize = 20;
        int rows = 4;
        int cols = 4;
        int boardWidth = cols * squareSize;
        int boardHeight = rows * squareSize;

        // Create a canvas that will hold the checkerboard pattern
        var checkerCanvas = document.CreateCanvas();

        // Build the checkerboard squares
        for (int y = 0; y < rows; y++)
        {
            for (int x = 0; x < cols; x++)
            {
                bool isDark = (x + y) % 2 == 0;
                var rect = new RectangleF(x * squareSize, y * squareSize, squareSize, squareSize);
                var geometry = document.Utils.CreateRectangle(rect);
                var path = checkerCanvas.AddPath(geometry);
                var brush = document.CreateSolidColorBrush(isDark ? Color.Black : Color.White);
                path.Fill = brush;
            }
        }

        // Create a visual brush from the checkerboard canvas
        var visualBrush = document.CreateVisualBrush(
            checkerCanvas,
            new RectangleF(0, 0, boardWidth, boardHeight),
            new RectangleF(0, 0, boardWidth, boardHeight));

        // Create a larger rectangle on the page and fill it with the visual brush
        var mainRect = new RectangleF(100, 100, 200, 200);
        var mainGeometry = document.Utils.CreateRectangle(mainRect);
        var mainPath = document.AddPath(mainGeometry);
        mainPath.Fill = visualBrush;

        // Save the XPS document
        string outputPath = "checkerboard_visual_brush.xps";
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
