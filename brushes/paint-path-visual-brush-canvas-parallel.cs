// Title: Paint a path with a visual brush sourced from a canvas containing parallel-line paths
// Description: Create an XPS document, paint a path with a visual brush sourced from a canvas containing parallel-line paths, and save XPS output.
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
        // Create a new XPS document
        var document = new XpsDocument();

        // Add a page (default size)
        document.AddPage();

        // Canvas on the page where the final shape will be placed
        var pageCanvas = document.AddCanvas();

        // Canvas that will serve as the visual source for the brush
        var visualCanvas = document.CreateCanvas();

        // Add several thin rectangles to act as parallel lines
        for (int i = 0; i < 5; i++)
        {
            var lineRect = new RectangleF(i * 20f, 0f, 2f, 100f);
            var lineGeometry = document.Utils.CreateRectangle(lineRect);
            var linePath = visualCanvas.AddPath(lineGeometry);
            var lineBrush = document.CreateSolidColorBrush(Color.Black);
            linePath.Fill = lineBrush;
        }

        // Create a visual brush using the visual canvas
        var visualBrush = document.CreateVisualBrush(
            visualCanvas,
            new RectangleF(0f, 0f, 100f, 100f), // viewbox
            new RectangleF(0f, 0f, 100f, 100f)  // viewport
        );

        // Create a larger rectangle that will be filled with the visual brush
        var bigRect = new RectangleF(0f, 0f, 200f, 200f);
        var bigGeometry = document.Utils.CreateRectangle(bigRect);
        var bigPath = pageCanvas.AddPath(bigGeometry);
        bigPath.Fill = visualBrush;

        // Save the XPS document
        string outputPath = "output.xps";
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
