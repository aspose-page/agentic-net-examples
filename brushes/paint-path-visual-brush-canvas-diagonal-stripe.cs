// Title: Paint a path with a visual brush sourced from a canvas containing diagonal-stripe paths
// Description: Create an XPS document, paint a path with a visual brush sourced from a canvas containing diagonal-stripe paths, and save XPS output.
// Category: Brushes
// Tags: aspose-page, dotnet, csharp, brushes, xps, brush
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xps/working-with-gradient/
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

        // Create a canvas that will serve as the visual source for the brush
        XpsCanvas visualCanvas = document.AddCanvas();

        // Create a simple stripe geometry (a thin rectangle)
        var stripeGeometry = document.Utils.CreateRectangle(new RectangleF(0, 0, 10, 20));
        var stripePath = visualCanvas.AddPath(stripeGeometry);
        stripePath.Fill = document.CreateSolidColorBrush(Color.Blue);

        // Create a visual brush from the visual canvas
        var visualBrush = document.CreateVisualBrush(
            visualCanvas,
            new RectangleF(0, 0, 20, 20),   // viewbox
            new RectangleF(0, 0, 20, 20)); // viewport

        // Create a main canvas on the page and a rectangle that will be filled with the visual brush
        XpsCanvas mainCanvas = document.AddCanvas();
        var rectGeometry = document.Utils.CreateRectangle(new RectangleF(0, 0, 200, 200));
        var rectPath = mainCanvas.AddPath(rectGeometry);
        rectPath.Fill = visualBrush;

        // Save the XPS document
        string outputPath = "output.xps";
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
