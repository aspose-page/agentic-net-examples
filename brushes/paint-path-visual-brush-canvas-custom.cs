// Title: Paint a path with a visual brush sourced from a canvas containing custom-sized tile paths
// Description: Create an XPS document, paint a path with a visual brush sourced from a canvas containing custom-sized tile paths, and save XPS output.
// Category: Brushes
// Tags: aspose-page, dotnet, csharp, brushes, xps, brush
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/aspose-page-for-net-19-6-release-notes/
// Source: https://docs.aspose.com/page/net/ps/working-with-textures/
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
        using var document = new XpsDocument();

        // Create a canvas that will serve as the visual for the brush
        var tileCanvas = document.CreateCanvas();

        // Create a rectangle geometry for the tile
        var tileGeometry = document.Utils.CreateRectangle(new RectangleF(0, 0, 20, 20));

        // Create a path from the geometry and fill it with a solid color brush
        var tilePath = document.CreatePath(tileGeometry);
        tilePath.Fill = document.CreateSolidColorBrush(Color.Blue);
        tileCanvas.Add(tilePath);

        // Create a visual brush using the tile canvas
        var visualBrush = document.CreateVisualBrush(
            tileCanvas,
            new RectangleF(0, 0, 20, 20),
            new RectangleF(0, 0, 20, 20));

        // Add a canvas to the page and draw a larger rectangle filled with the visual brush
        var pageCanvas = document.AddCanvas();
        var bigGeometry = document.Utils.CreateRectangle(new RectangleF(50, 50, 200, 200));
        var bigPath = document.CreatePath(bigGeometry);
        bigPath.Fill = visualBrush;
        pageCanvas.Add(bigPath);

        string outputPath = "output.xps";
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
