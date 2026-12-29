// Title: Add an image using XpsPath with XpsImageBrush
// Description: Create a new XPS document, add an image using XpsPath with XpsImageBrush, combine with XpsMatrix rotation, and save.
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
        var imagePath = "data/sample.jpg";
        var xpsImage = document.CreateImage(imagePath);

        // Define the rectangle where the image will be placed
        var rect = new RectangleF(100, 100, 200, 200);

        // Create an image brush using the image and the rectangle for both source and destination
        var imageBrush = document.CreateImageBrush(xpsImage, rect, rect);

        // Create a matrix and rotate it 45 degrees
        var matrix = document.CreateMatrix(1, 0, 0, 1, 0, 0);
        matrix.Rotate(45);
        imageBrush.Transform = matrix;

        // Create a rectangle geometry and then a path using that geometry
        var geometry = document.Utils.CreateRectangle(rect);
        var path = document.CreatePath(geometry);
        path.Fill = imageBrush;

        // Add the path to the document (active page)
        document.Add(path);

        // Save the XPS document
        var outputPath = "output.xps";
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
