// Title: Apply OpacityMask to a path containing a tiled brush pattern
// Description: Load an XPS document, apply OpacityMask to a path containing a tiled brush pattern, then save.
// Category: Transparency
// Tags: aspose-page, dotnet, csharp, transparency, xps, brush
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xps/working-with-transparency/
// Source: https://docs.aspose.com/page/net/xps/working-with-images/
// Source: https://docs.aspose.com/page/net/ps/working-with-textures/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.Drawing;
using Aspose.Page.XPS;
using Aspose.Page.XPS.XpsModel;

class Program
{
    static void Main()
    {
        string inputPath = "data/sample.xps";
        string outputPath = "output.xps";

        // Load existing XPS document
        var document = new XpsDocument(inputPath);

        // Create a canvas on the active page
        XpsCanvas canvas = document.AddCanvas();

        // Define rectangle geometry
        RectangleF rect = new RectangleF(100, 100, 200, 200);
        XpsPathGeometry geometry = document.Utils.CreateRectangle(rect);

        // Add path to the canvas
        XpsPath path = canvas.AddPath(geometry);

        // Create a tiled image brush for fill
        RectangleF viewbox = new RectangleF(0, 0, 100, 100);
        RectangleF viewport = new RectangleF(0, 0, 100, 100);
        XpsImageBrush tiledBrush = document.CreateImageBrush("data/sample.png", viewbox, viewport);
        path.Fill = tiledBrush;

        // Create an image brush to use as opacity mask
        XpsImageBrush maskBrush = document.CreateImageBrush("data/sample.transparent.png", viewbox, viewport);
        path.OpacityMask = maskBrush;

        // Save the modified XPS document
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
