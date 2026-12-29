// Title: Set XpsTileMode
// Description: Create a new XPS document, set XpsTileMode.Tile, configure XpsMatrix for rotation, add image via XpsPath, and save.
// Category: Images
// Tags: aspose-page, dotnet, csharp, images, xps, image
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xps/working-with-images/
// Source: https://docs.aspose.com/page/net/aspose-page-for-net-19-6-release-notes/
// Source: https://docs.aspose.com/page/net/xps/working-with-gradient/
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

        // Create an identity matrix and rotate it 45 degrees
        var matrix = document.CreateMatrix(1f, 0f, 0f, 1f, 0f, 0f);
        matrix.Rotate(45f);

        // Create an image brush from a sample image
        string imagePath = "data/sample.jpg";
        var imageBrush = document.CreateImageBrush(imagePath, new RectangleF(0, 0, 200, 200), new RectangleF(0, 0, 200, 200));
        // Set tiling mode
        imageBrush.TileMode = XpsTileMode.Tile;
        // Apply the rotation matrix to the brush
        imageBrush.Transform = matrix;

        // Create a rectangle geometry
        var rectGeometry = document.Utils.CreateRectangle(new RectangleF(0, 0, 200, 200));

        // Add the rectangle path to the document and fill it with the image brush
        var path = document.AddPath(rectGeometry);
        path.Fill = imageBrush;

        // Save the XPS document
        string outputPath = "output.xps";
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
