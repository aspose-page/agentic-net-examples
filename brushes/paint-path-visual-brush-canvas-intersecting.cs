// Title: Paint a path with a visual brush sourced from a canvas containing intersecting-line paths
// Description: Create an XPS document, paint a path with a visual brush sourced from a canvas containing intersecting-line paths, and save XPS output.
// Category: Brushes
// Tags: aspose-page, dotnet, csharp, brushes, xps, brush
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/aspose-page-for-net-19-6-release-notes/
// Source: https://docs.aspose.com/page/net/feature-list/
// Source: https://docs.aspose.com/page/net/xps/working-with-visual-brush/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.Drawing;
using Aspose.Page.XPS;
using Aspose.Page.XPS.XpsModel;

class Program
{
    static void Main()
    {
        // Create a new XPS document (contains a default page)
        var document = new XpsDocument();

        // Create a canvas that will be used as the visual source for the visual brush
        XpsCanvas visualCanvas = document.CreateCanvas();

        // Create two thin rectangles that intersect, forming a cross
        var horizGeom = document.Utils.CreateRectangle(new RectangleF(0, 40, 100, 5));
        var vertGeom  = document.Utils.CreateRectangle(new RectangleF(45, 0, 5, 100));

        // Convert geometries to paths and add them to the visual canvas
        var horizPath = document.CreatePath(horizGeom);
        var vertPath  = document.CreatePath(vertGeom);
        visualCanvas.Add(horizPath);
        visualCanvas.Add(vertPath);

        // Create a visual brush that uses the visual canvas as its content
        var visualBrush = document.CreateVisualBrush(
            visualCanvas,
            new RectangleF(0, 0, 100, 100),   // viewbox
            new RectangleF(0, 0, 100, 100)); // viewport

        // Create a main canvas on the page
        XpsCanvas mainCanvas = document.AddCanvas();

        // Create a larger rectangle that will be filled with the visual brush
        var filledGeom = document.Utils.CreateRectangle(new RectangleF(0, 0, 200, 200));
        var filledPath = document.CreatePath(filledGeom);
        filledPath.Fill = visualBrush;

        // Add the filled rectangle to the main canvas
        mainCanvas.Add(filledPath);

        // Save the XPS document
        string outputPath = "output.xps";
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
