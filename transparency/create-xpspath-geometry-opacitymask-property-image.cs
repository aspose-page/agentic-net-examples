// Title: Create an XpsPath with geometry
// Description: Load an XPS document, create an XpsPath with geometry and set its OpacityMask property with image, then save.
// Category: Transparency
// Tags: aspose-page, dotnet, csharp, transparency, xps, image
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xps/working-with-transparency/
// Source: https://docs.aspose.com/page/net/xps/working-with-images/
// Source: https://docs.aspose.com/page/net/xps/working-with-gradient/
// Verified: compiled and executed successfully (licensed)
using System;
using System.Drawing;
using Aspose.Page.XPS;
using Aspose.Page.XPS.Presentation.Image;

class Program
{
    static void Main()
    {
        // Create a new XPS document
        var document = new XpsDocument();

        // Add a page (width: 600, height: 800)
        document.AddPage(600, 800, false);

        // Create a canvas on the active page
        var canvas = document.AddCanvas();

        // Create an image brush by loading an image file
        var imagePath = document.Utils.CreateImage("data/sample.jpg", new RectangleF(0, 0, 200, 200), ImageMode.FitToBox);
        var imageBrush = imagePath.Fill;

        // Create a rectangle geometry
        var rectGeometry = document.Utils.CreateRectangle(new RectangleF(0, 0, 200, 200));

        // Create a path from the rectangle geometry and add it to the canvas
        var rectPath = canvas.AddPath(rectGeometry);
        rectPath.Fill = document.CreateSolidColorBrush(Color.Blue);
        rectPath.OpacityMask = imageBrush;

        // Save the XPS document
        string outputPath = "output.xps";
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
