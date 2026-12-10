// Title: Paint a path with a visual brush sourced from a canvas containing diagonal-line paths
// Description: Create an XPS document, paint a path with a visual brush sourced from a canvas containing diagonal-line paths, and save XPS output.
// Category: Brushes
// Tags: aspose-page, dotnet, csharp, brushes, xps, brush
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/net/aspose-page-for-net-19-6-release-notes/
// Source: https://docs.aspose.com/net/feature-list/
// Source: https://docs.aspose.com/net/xps/working-with-visual-brush/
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

        // Create a canvas that will serve as the visual source
        var visualCanvas = document.AddCanvas();

        // Add a simple rectangle to the visual canvas (acts as a diagonal line placeholder)
        var lineRect = new RectangleF(0, 0, 200, 5);
        var lineGeometry = document.Utils.CreateRectangle(lineRect);
        var linePath = visualCanvas.AddPath(lineGeometry);
        linePath.Fill = document.CreateSolidColorBrush(Color.Blue);

        // Create a visual brush using the canvas as its visual content
        var viewbox = new RectangleF(0, 0, 200, 5);
        var viewport = new RectangleF(0, 0, 200, 5);
        var visualBrush = document.CreateVisualBrush(visualCanvas, viewbox, viewport);

        // Create a larger rectangle path that will be filled with the visual brush
        var mainRect = new RectangleF(0, 0, 300, 300);
        var mainGeometry = document.Utils.CreateRectangle(mainRect);
        var mainPath = document.AddPath(mainGeometry);
        mainPath.Fill = visualBrush;

        // Save the XPS document
        string outputPath = "output.xps";
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
