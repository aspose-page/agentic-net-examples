// Title: Rectangle path
// Description: Create XpsDocument, rectangle path, fill with green brush, add image brush with fit width, and save rectImage.xps.
// Category: Graphics
// Tags: aspose-page, dotnet, csharp, graphics, xps, image, brush
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-textures/
// Source: https://docs.aspose.com/page/net/ps/working-with-transparency/
// Source: https://docs.aspose.com/page/net/xps/working-with-images/
// Verified: compiled and executed successfully (licensed)
using System;
using System.Drawing;
using Aspose.Page.XPS;
using Aspose.Page.XPS.XpsModel;

class Program
{
    static void Main()
    {
        // Create a new XPS document
        var document = new XpsDocument();

        // Define rectangle bounds
        var rect = new RectangleF(100, 100, 300, 200);

        // Create rectangle geometry and path, then fill it with a green solid brush
        var rectangleGeometry = document.Utils.CreateRectangle(rect);
        var rectanglePath = document.CreatePath(rectangleGeometry);
        rectanglePath.Fill = document.CreateSolidColorBrush(Color.Green);
        document.Add(rectanglePath);

        // Create an image path with default mode (fit width) and add it to the document
        var imagePath = document.Utils.CreateImage("data/sample.jpg", rect, default(ImageMode));
        document.Add(imagePath);

        // Save the XPS document
        var outputPath = "rectImage.xps";
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
