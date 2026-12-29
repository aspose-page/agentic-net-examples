// Title: Add an image using XpsPath with XpsImageBrush
// Description: Create a new XPS document, add an image using XpsPath with XpsImageBrush, combine with XpsMatrix translation, and save.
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
        // Create a new XPS document with a default page
        var document = new XpsDocument();
        var page = document.Page;
        page.Width = 600;
        page.Height = 800;

        // Load an image from the data folder
        string imagePath = "data/sample.jpg";
        var xpsImage = document.CreateImage(imagePath);

        // Define source and destination rectangles for the image brush
        var srcRect = new RectangleF(0, 0, 300, 300);
        var destRect = new RectangleF(0, 0, 300, 300);

        // Create an image brush
        var imageBrush = document.CreateImageBrush(xpsImage, srcRect, destRect);

        // Create a translation matrix and assign it to the brush
        var translateMatrix = document.CreateMatrix(1, 0, 0, 1, 100, 150);
        imageBrush.Transform = translateMatrix;

        // Create a canvas and add a rectangle path filled with the image brush
        var canvas = document.AddCanvas();
        var rectGeometry = document.Utils.CreateRectangle(new RectangleF(0, 0, 300, 300));
        var path = canvas.AddPath(rectGeometry);
        path.Fill = imageBrush;

        // Save the XPS document
        string outputPath = "output.xps";
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
