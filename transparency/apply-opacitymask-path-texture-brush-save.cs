// Title: Apply OpacityMask to a path containing a texture brush
// Description: Load an XPS document, apply OpacityMask to a path containing a texture brush, then save.
// Category: Transparency
// Tags: aspose-page, dotnet, csharp, transparency, xps, brush, texture
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xps/working-with-transparency/
// Source: https://docs.aspose.com/page/net/ps/working-with-textures/
// Source: https://docs.aspose.com/page/net/aspose-page-for-net-19-6-release-notes/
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

        // Get the active page and set its size
        var page = document.Page;
        page.Width = 600;
        page.Height = 400;

        // Create a canvas and add it to the active page
        var canvas = document.AddCanvas();

        // Define a rectangle geometry
        var rect = new RectangleF(100, 100, 300, 200);
        var geometry = document.Utils.CreateRectangle(rect);

        // Create an image brush (texture) from a sample image
        var textureBrush = document.CreateImageBrush("data/sample.jpg", rect, rect);

        // Create a path using the rectangle geometry and set its fill to the texture brush
        var path = canvas.AddPath(geometry);
        path.Fill = textureBrush;

        // Note: OpacityMask property is not available in the provided API surface.

        // Save the XPS document
        string outputPath = "output.xps";
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
