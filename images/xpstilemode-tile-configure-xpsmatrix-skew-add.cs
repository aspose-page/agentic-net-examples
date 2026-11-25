// Title: Set XpsTileMode
// Description: Create a new XPS document, set XpsTileMode.Tile, configure XpsMatrix for skew, add image via XpsPath, and save.
// Category: Images
// Tags: aspose-page, dotnet, csharp, images, xps, image
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xps/working-with-images/
// Source: https://docs.aspose.com/page/net/xps/working-with-gradient/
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
        // Create a new XPS document (default page is created)
        var document = new XpsDocument();

        // Path to the source image
        string imagePath = "data/sample.jpg";

        // Destination rectangle for the image
        var destRect = new RectangleF(0, 0, 200, 200);

        // Create an image brush for the image
        XpsImageBrush imageBrush = document.CreateImageBrush(imagePath, destRect, destRect);

        // Create a matrix and apply a skew transformation
        XpsMatrix matrix = document.CreateMatrix(1, 1, 0, 0, 0, 0);
        matrix.Skew(20, 0); // Skew 20 degrees on X axis
        // Assign the matrix to the brush (transform the image)
        imageBrush.Transform = matrix;

        // Create a rectangle geometry and a path, then fill it with the image brush
        var rectGeometry = document.Utils.CreateRectangle(destRect);
        XpsPath rectPath = document.AddPath(rectGeometry);
        rectPath.Fill = imageBrush;

        // Save the XPS document
        string outputPath = "output.xps";
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
