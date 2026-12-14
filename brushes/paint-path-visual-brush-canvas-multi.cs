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
        // Create a new XPS document
        var document = new XpsDocument();

        // Define page size
        const float pageWidth = 600f;
        const float pageHeight = 800f;
        const int pageCount = 3;
        const float cellSize = 100f;

        for (int i = 0; i < pageCount; i++)
        {
            // Add a new page and make it active
            var page = document.AddPage(pageWidth, pageHeight, true);
            document.SelectActivePage(document.ActivePage);

            // Create a canvas that will hold the grid rectangles
            var gridCanvas = document.CreateCanvas();

            // Populate the canvas with a grid of rectangles
            for (float x = 0; x < pageWidth; x += cellSize)
            {
                for (float y = 0; y < pageHeight; y += cellSize)
                {
                    var rect = new RectangleF(x, y, cellSize, cellSize);
                    var rectGeom = document.Utils.CreateRectangle(rect);
                    gridCanvas.AddPath(rectGeom);
                }
            }

            // Create a visual brush from the canvas
            var viewBox = new RectangleF(0, 0, pageWidth, pageHeight);
            var viewport = new RectangleF(0, 0, pageWidth, pageHeight);
            var visualBrush = document.CreateVisualBrush(gridCanvas, viewBox, viewport);

            // Create a path that covers the whole page and fill it with the visual brush
            var pageRectGeom = document.Utils.CreateRectangle(new RectangleF(0, 0, pageWidth, pageHeight));
            var pagePath = document.AddPath(pageRectGeom);
            pagePath.Fill = visualBrush;
        }

        // Save the XPS document
        const string outputPath = "output.xps";
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
