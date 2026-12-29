// Title: Paint a path with a visual brush sourced from a canvas containing crosshatch paths
// Description: Create an XPS document, paint a path with a visual brush sourced from a canvas containing crosshatch paths, and save XPS output.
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

class Program
{
    static void Main()
    {
        var document = new XpsDocument();

        // Create a canvas that will serve as the visual for the visual brush
        var visualCanvas = document.CreateCanvas();

        // Create a vertical thin rectangle (line) for crosshatch
        var verticalGeom = document.Utils.CreateRectangle(new RectangleF(45f, 0f, 10f, 100f));
        var verticalPath = document.CreatePath(verticalGeom);
        verticalPath.Fill = document.CreateSolidColorBrush(Color.Gray);
        visualCanvas.Add(verticalPath);

        // Create a horizontal thin rectangle (line) for crosshatch
        var horizontalGeom = document.Utils.CreateRectangle(new RectangleF(0f, 45f, 100f, 10f));
        var horizontalPath = document.CreatePath(horizontalGeom);
        horizontalPath.Fill = document.CreateSolidColorBrush(Color.Gray);
        visualCanvas.Add(horizontalPath);

        // Create a visual brush from the visual canvas
        var visualBrush = document.CreateVisualBrush(
            visualCanvas,
            new RectangleF(0f, 0f, 100f, 100f),   // viewbox
            new RectangleF(0f, 0f, 100f, 100f)); // viewport

        // Add a main canvas to the active page
        var mainCanvas = document.AddCanvas();

        // Create a larger rectangle that will be filled with the visual brush
        var bigGeom = document.Utils.CreateRectangle(new RectangleF(0f, 0f, 200f, 200f));
        var filledRect = document.CreatePath(bigGeom);
        filledRect.Fill = visualBrush;
        mainCanvas.Add(filledRect);

        // Save the XPS document
        string outputPath = "output.xps";
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
