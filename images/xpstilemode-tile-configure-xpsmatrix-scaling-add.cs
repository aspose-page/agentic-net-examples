// Title: Set XpsTileMode
// Description: Create a new XPS document, set XpsTileMode.Tile, configure XpsMatrix for scaling, add image via XpsPath, and save.
// Category: Images
// Tags: aspose-page, dotnet, csharp, images, xps, image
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
        // Create a new XPS document (default page is created)
        var document = new XpsDocument();

        // Create a matrix and apply scaling (e.g., 2x scaling)
        var matrix = document.CreateMatrix(1f, 0f, 0f, 1f, 0f, 0f);
        matrix.Scale(2f, 2f);

        // Define the rectangle where the image will be tiled
        var rect = new RectangleF(0f, 0f, 200f, 200f);

        // Create an image brush from a sample image
        var imagePath = "data/sample.jpg";
        var imageBrush = document.CreateImageBrush(imagePath, rect, rect);
        imageBrush.TileMode = XpsTileMode.Tile;

        // Create a rectangle geometry and a path that uses the image brush
        var rectGeometry = document.Utils.CreateRectangle(rect);
        var canvas = document.AddCanvas();
        var path = canvas.AddPath(rectGeometry);
        path.Fill = imageBrush;

        // Save the XPS document
        var outputPath = "output.xps";
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
