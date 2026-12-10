// Title: Apply OpacityMask to a path containing a tiled brush pattern
// Description: Load an XPS document, apply OpacityMask to a path containing a tiled brush pattern, then save.
// Category: Transparency
// Tags: aspose-page, dotnet, csharp, transparency, xps, brush
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xps/working-with-transparency/
// Source: https://docs.aspose.com/page/net/xps/working-with-images/
// Source: https://docs.aspose.com/page/net/ps/working-with-textures/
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

        // Add a default page
        document.AddPage();

        // Define rectangle area for the shape
        var rect = new RectangleF(100, 100, 300, 200);

        // Create a tiled image brush
        var tileBrush = document.CreateImageBrush(
            "data/sample.png",
            new RectangleF(0, 0, 100, 100),   // viewbox
            new RectangleF(0, 0, 100, 100)); // viewport (tiled)

        // Create an opacity mask brush from another image
        var maskBrush = document.CreateImageBrush(
            "data/sample.tif",
            new RectangleF(0, 0, 100, 100),
            new RectangleF(0, 0, 100, 100));

        // Create rectangle geometry using the utility method
        XpsPathGeometry rectGeometry = document.Utils.CreateRectangle(rect);

        // Create a path from the geometry
        XpsPath rectPath = document.CreatePath(rectGeometry);
        rectPath.Fill = tileBrush;
        rectPath.OpacityMask = maskBrush;

        // Add the path to the document
        document.Add(rectPath);

        // Save the XPS document
        string outputPath = "output.xps";
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
