// Title: Paint a path with a visual brush sourced from a canvas containing grid-line tile paths
// Description: Create an XPS document, paint a path with a visual brush sourced from a canvas containing grid-line tile paths, and save XPS output.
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
        var page = document.Page;
        page.Width = 300;
        page.Height = 300;

        // Create a small canvas that will serve as the visual source (grid tile)
        var tileCanvas = document.AddCanvas();

        // Create a thin horizontal line as a rectangle path
        var lineGeometry = document.Utils.CreateRectangle(new RectangleF(0, 0, 100, 1));
        var linePath = tileCanvas.AddPath(lineGeometry);
        linePath.Fill = document.CreateSolidColorBrush(Color.Black);

        // Create a visual brush using the tile canvas
        var visualBrush = document.CreateVisualBrush(
            tileCanvas,
            new RectangleF(0, 0, 100, 100), // viewbox
            new RectangleF(0, 0, 100, 100)  // viewport
        );

        // Create a larger rectangle and fill it with the visual brush
        var bigGeometry = document.Utils.CreateRectangle(new RectangleF(0, 0, 300, 300));
        var bigPath = document.AddPath(bigGeometry);
        bigPath.Fill = visualBrush;

        // Save the XPS document
        string outputPath = "output.xps";
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
