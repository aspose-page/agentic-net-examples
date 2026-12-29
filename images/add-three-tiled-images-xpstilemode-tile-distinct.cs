// Title: Add three tiled images using XpsTileMode
// Description: Create a new XPS document, add three tiled images using XpsTileMode.Tile with distinct XpsMatrix translations, and save.
// Category: Images
// Tags: aspose-page, dotnet, csharp, images, xps
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xps/working-with-images/
// Source: https://docs.aspose.com/page/net/aspose-page-for-net-19-6-release-notes/
// Source: https://docs.aspose.com/page/net/convert/xps-to-tiff/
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

        // Add a canvas to the active page
        var canvas = document.AddCanvas();

        // Path to the source image (ensure the file exists in the data folder)
        string imagePath = "data/sample.jpg";

        // Define common viewbox and viewport for tiling
        var viewBox = new RectangleF(0, 0, 200, 200);
        var viewPort = new RectangleF(0, 0, 100, 100);

        // Create three tiled images with different translations
        for (int i = 0; i < 3; i++)
        {
            // Create an image brush with tiling mode
            var imageBrush = document.CreateImageBrush(imagePath, viewBox, viewPort);
            imageBrush.TileMode = XpsTileMode.Tile;

            // Define a rectangle where the tiled image will be drawn
            var rect = new RectangleF(i * 210, 0, 200, 200);
            var geometry = document.Utils.CreateRectangle(rect); // XpsPathGeometry

            // Create a path from the geometry and set its fill
            var path = canvas.AddPath(geometry); // XpsPath
            path.Fill = imageBrush;

            // Apply a distinct translation to each tiled image
            var matrix = document.CreateMatrix(1, 0, 0, 1, i * 10, i * 10);
            path.RenderTransform = matrix;
        }

        // Save the XPS document
        string outputPath = "output.xps";
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
