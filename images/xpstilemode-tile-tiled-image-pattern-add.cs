// Title: Set XpsTileMode
// Description: Create a new XPS document, set XpsTileMode.Tile for tiled image pattern, add image via XpsPath, and save.
// Category: Images
// Tags: aspose-page, dotnet, csharp, images, xps, image
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xps/working-with-images/
// Source: https://docs.aspose.com/page/net/xps/working-with-transparency/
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
        // Create a new XPS document with a default page
        var document = new XpsDocument();
        document.AddPage();

        // Create an image brush from a sample image and set tiling mode
        string imagePath = "data/sample.jpg";
        var sourceRect = new RectangleF(0, 0, 100, 100);
        var viewRect = new RectangleF(0, 0, 100, 100);
        var imageBrush = document.CreateImageBrush(imagePath, sourceRect, viewRect);
        imageBrush.TileMode = XpsTileMode.Tile;

        // Create a rectangle geometry to fill with the tiled image
        var rectGeometry = document.Utils.CreateRectangle(new RectangleF(0, 0, 300, 300));

        // Add a canvas to the active page and place the path with the image brush
        var canvas = document.AddCanvas();
        var path = canvas.AddPath(rectGeometry);
        path.Fill = imageBrush;

        // Save the XPS document
        string outputPath = "output.xps";
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
