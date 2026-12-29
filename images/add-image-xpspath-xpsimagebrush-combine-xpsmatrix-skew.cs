// Title: Add an image using XpsPath with XpsImageBrush
// Description: Create a new XPS document, add an image using XpsPath with XpsImageBrush, combine with XpsMatrix skew, and save.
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

        // Load an image from the data folder
        string imagePath = "data/sample.jpg";
        XpsImage xpsImage = document.CreateImage(imagePath);

        // Define source and destination rectangles for the image brush
        // Source rectangle uses normalized coordinates (full image)
        var srcRect = new RectangleF(0, 0, 1, 1);
        var destRect = new RectangleF(100, 100, 300, 200);

        // Create an image brush using the XPS image
        XpsImageBrush imageBrush = document.CreateImageBrush(xpsImage, srcRect, destRect);

        // Define rectangle geometry
        var rect = new RectangleF(100, 100, 300, 200);
        XpsPathGeometry rectGeometry = document.Utils.CreateRectangle(rect);

        // Apply a skew transformation to the geometry
        XpsMatrix matrix = document.CreateMatrix(1, 0, 0, 1, 0, 0);
        matrix.Skew(20, 0); // Skew 20 degrees on X axis
        rectGeometry.Transform = matrix;

        // Add a canvas and a path to the active page
        XpsCanvas canvas = document.AddCanvas();
        XpsPath path = canvas.AddPath(rectGeometry);
        path.Fill = imageBrush;

        // Save the XPS document
        string outputPath = "output.xps";
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
