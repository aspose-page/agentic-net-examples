// Title: Rectangle path
// Description: Create XpsDocument, rectangle path, fill with green brush, add image brush with fit width, and save rectGreenImage.xps.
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
using Aspose.Page.XPS.Presentation.Image;

class Program
{
    static void Main()
    {
        // Create a new XPS document with a default page
        var document = new XpsDocument();
        var page = document.AddPage();
        var canvas = document.AddCanvas();

        // Define rectangle bounds
        RectangleF rect = new RectangleF(100, 100, 300, 200);

        // Create rectangle geometry and path, fill with green solid brush
        var rectGeometry = document.Utils.CreateRectangle(rect);
        var rectPath = canvas.AddPath(rectGeometry);
        rectPath.Fill = document.CreateSolidColorBrush(Color.Green);

        // Create an image path that fits the rectangle width
        var imagePath = document.Utils.CreateImage("data/sample.jpg", rect, ImageMode.FitToWidth);
        // Add the image path to the canvas
        canvas.AddPath(imagePath.Data);

        // Save the XPS document
        string outputPath = "rectGreenImage.xps";
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
