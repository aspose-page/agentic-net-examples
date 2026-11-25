// Title: Paint a path with a visual brush sourced from a canvas containing grid-line paths
// Description: Create an XPS document, paint a path with a visual brush sourced from a canvas containing grid-line paths, and save XPS output.
// Category: Brushes
// Tags: aspose-page, dotnet, csharp, brushes, xps, brush
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/net/xps/working-with-visual-brush/
// Source: https://docs.aspose.com/net/aspose-page-for-net-19-6-release-notes/
// Source: https://docs.aspose.com/net/feature-list/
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

        float pageWidth = document.Page.Width;
        float pageHeight = document.Page.Height;

        // Create a canvas that will hold the grid lines
        XpsCanvas gridCanvas = document.AddCanvas();

        // Solid black brush for grid lines
        XpsSolidColorBrush blackBrush = document.CreateSolidColorBrush(Color.Black);

        // Draw vertical grid lines
        for (float x = 0; x <= pageWidth; x += 100)
        {
            var rect = new RectangleF(x, 0, 1, pageHeight);
            var geometry = document.Utils.CreateRectangle(rect);
            var path = gridCanvas.AddPath(geometry);
            path.Fill = blackBrush;
        }

        // Draw horizontal grid lines
        for (float y = 0; y <= pageHeight; y += 100)
        {
            var rect = new RectangleF(0, y, pageWidth, 1);
            var geometry = document.Utils.CreateRectangle(rect);
            var path = gridCanvas.AddPath(geometry);
            path.Fill = blackBrush;
        }

        // Create a visual brush using the grid canvas
        var visualBrush = document.CreateVisualBrush(
            gridCanvas,
            new RectangleF(0, 0, pageWidth, pageHeight),
            new RectangleF(0, 0, pageWidth, pageHeight));

        // Create a path that covers the whole page and fill it with the visual brush
        var pageGeometry = document.Utils.CreateRectangle(new RectangleF(0, 0, pageWidth, pageHeight));
        var pagePath = document.AddPath(pageGeometry);
        pagePath.Fill = visualBrush;

        // Save the XPS document
        string outputPath = "output.xps";
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
