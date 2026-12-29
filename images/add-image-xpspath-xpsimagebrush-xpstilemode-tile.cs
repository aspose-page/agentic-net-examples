// Title: Add an image using XpsPath with XpsImageBrush
// Description: Create a new XPS document, add an image using XpsPath with XpsImageBrush, then set XpsTileMode.Tile, and save.
// Category: Images
// Tags: aspose-page, dotnet, csharp, images, xps, image
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xps/working-with-images/
// Source: https://docs.aspose.com/page/net/xps/working-with-gradient/
// Source: https://docs.aspose.com/page/net/xps/working-with-transparency/
// Verified: compiled and executed successfully (evaluation)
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
        var page = document.AddPage();

        // Load an image from the data folder
        var imagePath = "data/sample.jpg";
        var image = document.CreateImage(imagePath);

        // Define viewbox (source region) and viewport (target region) for the brush
        var viewbox = new RectangleF(0, 0, 100, 100);
        var viewport = new RectangleF(0, 0, 100, 100);

        // Create an image brush and set tiling mode
        var brush = document.CreateImageBrush(image, viewbox, viewport);
        brush.TileMode = XpsTileMode.Tile;

        // Create a rectangle geometry to fill with the tiled image
        var rect = new RectangleF(0, 0, 300, 300);
        var rectGeometry = document.Utils.CreateRectangle(rect);

        // Add a canvas to the page and create a path with the rectangle geometry
        var canvas = document.AddCanvas();
        var path = canvas.AddPath(rectGeometry);
        path.Fill = brush;

        // Save the XPS document
        var outputPath = "output.xps";
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
