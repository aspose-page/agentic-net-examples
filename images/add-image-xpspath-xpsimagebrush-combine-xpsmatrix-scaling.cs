// Title: Add an image using XpsPath with XpsImageBrush
// Description: Create a new XPS document, add an image using XpsPath with XpsImageBrush, combine with XpsMatrix scaling, and save.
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
        var image = document.CreateImage("data/sample.jpg");

        // Destination rectangle where the image will be placed
        var rect = new RectangleF(0, 0, 200, 200);

        // Create an image brush using the image and the rectangle
        var imageBrush = document.CreateImageBrush(image, rect, rect);

        // Create a rectangle geometry
        var geometry = document.Utils.CreateRectangle(rect);

        // Create a path with the geometry and set the image brush as its fill
        var path = document.CreatePath(geometry);
        path.Fill = imageBrush;

        // Create a scaling matrix (scale to 50%)
        var matrix = document.CreateMatrix(1, 0, 0, 1, 0, 0);
        matrix.Scale(0.5f, 0.5f);

        // Apply the scaling transform to the path
        path.RenderTransform = matrix;

        // Add the path to the active page
        document.Add(path);

        // Save the XPS document
        var outputPath = "output.xps";
        document.Save(outputPath);

        Console.WriteLine($"Saved {outputPath}");
    }
}
