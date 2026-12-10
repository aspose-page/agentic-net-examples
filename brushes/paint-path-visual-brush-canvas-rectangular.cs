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

        // Create a canvas that will hold the grid pattern
        XpsCanvas gridCanvas = document.CreateCanvas();

        // Define a small rectangle geometry for the grid cell
        XpsPathGeometry cellGeometry = document.Utils.CreateRectangle(new RectangleF(0, 0, 20, 20));

        // Add the rectangle path to the canvas
        XpsPath cellPath = gridCanvas.AddPath(cellGeometry);
        cellPath.Stroke = document.CreateSolidColorBrush(Color.Black);
        cellPath.StrokeThickness = 0.5f;

        // Create a visual brush from the canvas (grid pattern)
        XpsVisualBrush visualBrush = document.CreateVisualBrush(
            gridCanvas,
            new RectangleF(0, 0, 20, 20),   // viewbox (source rectangle)
            new RectangleF(0, 0, 20, 20));  // viewport (target rectangle)

        // Create a larger rectangle on the page and fill it with the visual brush
        XpsPathGeometry bigRectGeometry = document.Utils.CreateRectangle(new RectangleF(0, 0, 200, 200));
        XpsPath bigRectPath = document.AddPath(bigRectGeometry);
        bigRectPath.Fill = visualBrush;

        // Save the XPS document
        string outputPath = "output.xps";
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
