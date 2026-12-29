// Title: Apply OpacityMask to a path containing a texture brush
// Description: Load an XPS document, apply OpacityMask to a path containing a texture brush, then save.
// Category: Transparency
// Tags: aspose-page, dotnet, csharp, transparency, xps, brush, texture
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xps/working-with-transparency/
// Source: https://docs.aspose.com/page/net/ps/working-with-textures/
// Source: https://docs.aspose.com/page/net/aspose-page-for-net-19-6-release-notes/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.Drawing;
using Aspose.Page.XPS;
using Aspose.Page.XPS.XpsModel;

class Program
{
    static void Main()
    {
        // Load existing XPS document
        var doc = new XpsDocument("data/sample.xps");
        // Select the first page (pages are 1‑based)
        doc.SelectActivePage(1);
        // Add a canvas to the active page
        XpsCanvas canvas = doc.AddCanvas();

        // Define a rectangle geometry
        RectangleF rect = new RectangleF(100, 100, 200, 150);
        XpsPathGeometry geometry = doc.Utils.CreateRectangle(rect);

        // Add a path with the rectangle geometry
        XpsPath path = canvas.AddPath(geometry);

        // Create a texture brush from an image file
        XpsImageBrush textureBrush = doc.CreateImageBrush(
            "data/sample.png",
            new RectangleF(0, 0, 1, 1),   // viewbox
            new RectangleF(0, 0, 1, 1));  // viewport

        // Apply the texture brush as fill
        path.Fill = textureBrush;

        // Create an opacity mask brush from a transparent image
        XpsImageBrush maskBrush = doc.CreateImageBrush(
            "data/sample.transparent.png",
            new RectangleF(0, 0, 1, 1),
            new RectangleF(0, 0, 1, 1));

        // Apply the opacity mask to the path
        path.OpacityMask = maskBrush;

        // Save the modified XPS document
        string outputPath = "output.xps";
        doc.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
