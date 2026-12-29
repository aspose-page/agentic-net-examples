// Title: Add three tiled images using XpsTileMode
// Description: Create a new XPS document, add three tiled images using XpsTileMode.Tile with distinct XpsMatrix scales, and save.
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
using System.IO;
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

        // Path to the sample image (ensure the file exists in the data folder)
        string imagePath = Path.Combine("data", "sample.jpg");

        // Create three tiled images with different scaling matrices
        for (int i = 0; i < 3; i++)
        {
            // Destination rectangle where the tiled pattern will be drawn
            RectangleF destRect = new RectangleF(0, 0, 200, 200);
            // Source rectangle (full image)
            RectangleF srcRect = new RectangleF(0, 0, 100, 100);

            // Create an image brush from the file
            var imageBrush = document.CreateImageBrush(imagePath, srcRect, destRect);
            imageBrush.TileMode = XpsTileMode.Tile;

            // Create a transformation matrix with a distinct scale for each image
            var matrix = document.CreateMatrix(1, 0, 0, 1, 0, 0);
            float scale = 0.5f + i * 0.5f; // 0.5, 1.0, 1.5
            matrix.Scale(scale, scale);
            imageBrush.Transform = matrix;

            // Define a rectangle geometry where the brush will be applied
            var rectGeometry = document.Utils.CreateRectangle(new RectangleF(50 + i * 220, 50, 200, 200));

            // Create a path, set its fill to the image brush, and add it to the canvas
            var path = document.CreatePath(rectGeometry);
            path.Fill = imageBrush;
            canvas.Add(path);
        }

        // Save the XPS document
        string outputPath = "output.xps";
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
