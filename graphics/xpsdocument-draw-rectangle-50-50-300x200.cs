// Title: XpsDocument
// Description: XpsDocument, draw a rectangle at (50,50) 300x200, apply stroke, overlay an image with fit width, and save rectWithImage.xps.
// Category: Graphics
// Tags: aspose-page, dotnet, csharp, graphics, xps, image
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xps/working-with-images/
// Source: https://docs.aspose.com/page/net/ps/working-with-shapes/
// Source: https://docs.aspose.com/page/net/ps/working-with-textures/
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
        document.AddPage();

        // Add a canvas to the active page
        XpsCanvas canvas = document.AddCanvas();

        // Define rectangle bounds
        var rectBounds = new RectangleF(50, 50, 300, 200);

        // Create rectangle geometry
        XpsPathGeometry rectGeometry = document.Utils.CreateRectangle(rectBounds);

        // Create a path for the rectangle
        XpsPath rectPath = document.CreatePath(rectGeometry);
        rectPath.Stroke = document.CreateSolidColorBrush(Color.Red);
        rectPath.StrokeThickness = 2;

        // Add rectangle path to canvas
        canvas.Add(rectPath);

        // Add an image that fits to the rectangle width
        XpsPath imagePath = document.Utils.CreateImage(
            "data/sample.jpg",
            rectBounds,
            ImageMode.FitToWidth);

        // Add image path to canvas (overlays the rectangle)
        canvas.Add(imagePath);

        // Save the XPS document
        string outputPath = "rectWithImage.xps";
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
