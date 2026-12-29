// Title: Create XpsImageBrush with image source
// Description: Create a new XPS document, create XpsImageBrush with image source, apply to XpsPath, and save.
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
using System.IO;
using Aspose.Page.XPS;
using Aspose.Page.XPS.XpsModel;

class Program
{
    static void Main()
    {
        // Path to the source image (ensure the file exists in the data folder)
        string imagePath = Path.Combine("data", "sample.jpg");
        // Output XPS file
        string outputPath = "output.xps";

        // Create a new XPS document (contains a default page)
        var document = new XpsDocument();

        // Create an XpsImage from the file
        XpsImage image = document.CreateImage(imagePath);

        // Define source and destination rectangles for the image brush
        // Here we use the same size for simplicity
        var sourceRect = new RectangleF(0, 0, 100, 100);
        var destRect = new RectangleF(0, 0, 200, 200);

        // Create an image brush using the image and rectangles
        XpsImageBrush imageBrush = document.CreateImageBrush(image, sourceRect, destRect);

        // Create a rectangle geometry that will be filled with the image brush
        var rect = new RectangleF(0, 0, 200, 200);
        var geometry = document.Utils.CreateRectangle(rect);

        // Add a canvas to the document and place the path on it
        var canvas = document.AddCanvas();
        var path = canvas.AddPath(geometry);
        path.Fill = imageBrush;

        // Save the XPS document
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
