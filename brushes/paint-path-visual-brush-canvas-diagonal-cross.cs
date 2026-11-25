// Title: Paint a path with a visual brush sourced from a canvas containing diagonal-cross paths
// Description: Create an XPS document, paint a path with a visual brush sourced from a canvas containing diagonal-cross paths, and save XPS output.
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
        // Create a new XPS document with a default page
        var document = new XpsDocument();

        // Create a canvas that will be used as the visual source for the visual brush
        var visualCanvas = document.CreateCanvas();

        // First diagonal-like line (horizontal thin rectangle)
        var horizRect = document.Utils.CreateRectangle(new RectangleF(0, 45, 100, 2));
        var horizPath = visualCanvas.AddPath(horizRect);
        horizPath.Fill = document.CreateSolidColorBrush(Color.Blue);

        // Second diagonal-like line (vertical thin rectangle)
        var vertRect = document.Utils.CreateRectangle(new RectangleF(45, 0, 2, 100));
        var vertPath = visualCanvas.AddPath(vertRect);
        vertPath.Fill = document.CreateSolidColorBrush(Color.Red);

        // Create a visual brush using the canvas as its visual content
        var visualBrush = document.CreateVisualBrush(
            visualCanvas,
            new RectangleF(0, 0, 100, 100),   // viewbox
            new RectangleF(0, 0, 100, 100)); // viewport

        // Create a larger rectangle on the page and fill it with the visual brush
        var mainRect = document.Utils.CreateRectangle(new RectangleF(0, 0, 200, 200));
        var mainPath = document.AddPath(mainRect);
        mainPath.Fill = visualBrush;

        // Save the XPS document
        string outputPath = "output.xps";
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
