// Title: Create XpsImageBrush with image source
// Description: Create a new XPS document, create XpsImageBrush with image source, set tile mode to None, apply to XpsPath, and save.
// Category: Images
// Tags: aspose-page, dotnet, csharp, images, xps, image
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xps/working-with-images/
// Source: https://docs.aspose.com/page/net/xps/working-with-transparency/
// Source: https://docs.aspose.com/page/net/xps/working-with-gradient/
// Verified: compiled and executed successfully (licensed)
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
        XpsImage image = document.CreateImage(imagePath);

        // Define source and destination rectangles (using arbitrary size)
        var sourceRect = new RectangleF(0, 0, 200, 200);
        var destRect = new RectangleF(0, 0, 200, 200);

        // Create an XpsImageBrush with tile mode default (None)
        XpsImageBrush imageBrush = document.CreateImageBrush(image, sourceRect, destRect);

        // Create a rectangle geometry
        var rectGeometry = document.Utils.CreateRectangle(new RectangleF(0, 0, 200, 200));

        // Add the path to the document and apply the image brush as fill
        XpsPath path = document.AddPath(rectGeometry);
        path.Fill = imageBrush;

        // Save the XPS document
        string outputPath = "output.xps";
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
