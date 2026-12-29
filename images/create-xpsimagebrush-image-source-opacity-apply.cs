// Title: Create XpsImageBrush with image source
// Description: Create a new XPS document, create XpsImageBrush with image source, set opacity, apply to XpsPath, and save.
// Category: Images
// Tags: aspose-page, dotnet, csharp, images, xps, image
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xps/working-with-transparency/
// Source: https://docs.aspose.com/page/net/xps/working-with-images/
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
        // Create a new XPS document with a default page
        var document = new XpsDocument();

        // Add a canvas to the active page
        XpsCanvas canvas = document.AddCanvas();

        // Load an image from the data folder
        string imagePath = "data/sample.jpg";
        XpsImage image = document.CreateImage(imagePath);

        // Define source and destination rectangles for the image brush
        var sourceRect = new RectangleF(0, 0, 200, 200);
        var destRect = new RectangleF(0, 0, 200, 200);

        // Create an image brush using the image
        XpsImageBrush imageBrush = document.CreateImageBrush(image, sourceRect, destRect);

        // Set opacity (0.0 = fully transparent, 1.0 = fully opaque)
        imageBrush.Opacity = 0.5f;

        // Create a rectangle geometry to apply the brush
        var rect = new RectangleF(50, 50, 200, 200);
        var geometry = document.Utils.CreateRectangle(rect);

        // Add the path to the canvas and set its fill to the image brush
        XpsPath path = canvas.AddPath(geometry);
        path.Fill = imageBrush;

        // Save the XPS document
        string outputPath = "output.xps";
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
