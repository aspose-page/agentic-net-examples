// Title: Create XpsImageBrush with image source
// Description: Create a new XPS document, create XpsImageBrush with image source, combine with XpsMatrix, apply to XpsPath, and save.
// Category: Images
// Tags: aspose-page, dotnet, csharp, images, xps, image
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xps/working-with-images/
// Source: https://docs.aspose.com/page/net/xps/working-with-transparency/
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
        var document = new XpsDocument();

        // Load image from sample file
        var imagePath = "data/sample.jpg";
        var xpsImage = document.CreateImage(imagePath);

        // Define source and viewport rectangles for the brush
        var sourceRect = new RectangleF(0, 0, 200, 200);
        var viewportRect = new RectangleF(0, 0, 200, 200);

        // Create an image brush
        var imageBrush = document.CreateImageBrush(xpsImage, sourceRect, viewportRect);

        // Create a matrix, apply a scaling transform, and assign to the brush
        var matrix = document.CreateMatrix(1, 0, 0, 1, 0, 0);
        matrix.Scale(0.5f, 0.5f);
        imageBrush.Transform = matrix;

        // Create a rectangle geometry
        var rect = new RectangleF(0, 0, 400, 400);
        var geometry = document.Utils.CreateRectangle(rect);

        // Add a path using the geometry and set its fill to the image brush
        var path = document.AddPath(geometry);
        path.Fill = imageBrush;

        // Save the XPS document
        var outputPath = "output.xps";
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
