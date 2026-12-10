// Title: Paint a path with a visual brush sourced from a canvas containing multi-page grid paths
// Description: Create an XPS document, paint a path with a visual brush sourced from a canvas containing multi-page grid paths, and save XPS output.
// Category: Brushes
// Tags: aspose-page, dotnet, csharp, brushes, xps, page, brush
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

        // Configure page size
        var page = document.Page;
        page.Width = 600f;
        page.Height = 800f;

        // Create a canvas that will serve as the visual source (grid)
        var gridCanvas = document.CreateCanvas();

        // Add a simple grid: multiple rectangles forming a checker pattern
        int rows = 4;
        int cols = 4;
        float cellWidth = page.Width / cols;
        float cellHeight = page.Height / rows;
        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < cols; c++)
            {
                var rectGeom = document.Utils.CreateRectangle(
                    new RectangleF(c * cellWidth, r * cellHeight, cellWidth, cellHeight));

                var rectPath = gridCanvas.AddPath(rectGeom);

                // Alternate colors for visual effect
                var fillColor = ((r + c) % 2 == 0) ? Color.LightGray : Color.White;
                var brush = document.CreateSolidColorBrush(fillColor);
                rectPath.Fill = brush;
            }
        }

        // Create a visual brush using the grid canvas
        var sourceRect = new RectangleF(0, 0, page.Width, page.Height);
        var viewPort = new RectangleF(0, 0, page.Width, page.Height);
        var visualBrush = document.CreateVisualBrush(gridCanvas, sourceRect, viewPort);

        // Add a canvas to the page to hold the main path
        var pageCanvas = document.AddCanvas();

        // Create a path (large rectangle) on the page and fill it with the visual brush
        var mainGeom = document.Utils.CreateRectangle(new RectangleF(100, 100, 400, 600));
        var mainPath = pageCanvas.AddPath(mainGeom);
        mainPath.Fill = visualBrush;

        // Save the XPS document
        string outputPath = "output.xps";
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
