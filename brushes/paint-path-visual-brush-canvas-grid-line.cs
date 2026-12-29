// Title: Paint a path with a visual brush sourced from a canvas containing grid-line tile paths
// Description: Create an XPS document, paint a path with a visual brush sourced from a canvas containing grid-line tile paths, and save XPS output.
// Category: Brushes
// Tags: aspose-page, dotnet, csharp, brushes, xps, brush
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xps/working-with-visual-brush/
// Source: https://docs.aspose.com/page/net/aspose-page-for-net-19-6-release-notes/
// Source: https://docs.aspose.com/page/net/feature-list/
// Verified: compiled and executed successfully (evaluation)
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

        // Add a canvas to the active page (this will be the main drawing surface)
        XpsCanvas pageCanvas = document.AddCanvas();

        // -------------------------------------------------
        // Create a small canvas that will serve as the visual for the brush (grid tile)
        // -------------------------------------------------
        XpsCanvas gridCanvas = document.CreateCanvas();

        // Define a rectangle that represents the tile area
        var tileRect = new RectangleF(0, 0, 20, 20);
        // Create a rectangle geometry (no fill, only stroke) for the grid line
        XpsPathGeometry tileGeometry = document.Utils.CreateRectangle(tileRect);
        // Create a path from the geometry
        XpsPath tilePath = document.CreatePath(tileGeometry);
        // Create a solid color brush for the stroke (light gray)
        var strokeBrush = document.CreateSolidColorBrush(Color.LightGray);
        tilePath.Stroke = strokeBrush;
        tilePath.StrokeThickness = 0.5f;
        // Add the rectangle path to the grid canvas
        gridCanvas.Add(tilePath);

        // -------------------------------------------------
        // Create a visual brush from the grid canvas
        // -------------------------------------------------
        XpsVisualBrush visualBrush = document.CreateVisualBrush(gridCanvas, tileRect, tileRect);

        // -------------------------------------------------
        // Create a larger rectangle that will be filled with the visual brush
        // -------------------------------------------------
        var bigRect = new RectangleF(50, 50, 300, 200);
        XpsPathGeometry bigGeometry = document.Utils.CreateRectangle(bigRect);
        XpsPath bigPath = document.CreatePath(bigGeometry);
        bigPath.Fill = visualBrush;
        // Optionally add a stroke to see the outer border
        var borderBrush = document.CreateSolidColorBrush(Color.Black);
        bigPath.Stroke = borderBrush;
        bigPath.StrokeThickness = 1f;

        // Add the big rectangle to the page canvas
        pageCanvas.Add(bigPath);

        // Save the XPS document
        string outputPath = "output.xps";
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
