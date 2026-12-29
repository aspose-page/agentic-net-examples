// Title: Rectangle path
// Description: Create XpsDocument, rectangle path, fill with green brush, add image brush with fit width, and save rectImage.xps.
// Category: Graphics
// Tags: aspose-page, dotnet, csharp, graphics, xps, image, brush
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-textures/
// Source: https://docs.aspose.com/page/net/ps/working-with-transparency/
// Source: https://docs.aspose.com/page/net/xps/working-with-images/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.Drawing;
using Aspose.Page.XPS;
using Aspose.Page.XPS.XpsModel;

class Program
{
    static void Main()
    {
        string outputPath = "rectImage.xps";
        var document = new XpsDocument();

        // Create and activate a page
        document.AddPage(true);

        // Create a green solid color brush
        var greenBrush = document.CreateSolidColorBrush(Color.Green);

        // Create rectangle geometry and path, then fill it
        var rect = new RectangleF(100, 100, 300, 200);
        XpsPathGeometry rectGeometry = document.Utils.CreateRectangle(rect);
        XpsPath rectPath = document.CreatePath(rectGeometry);
        rectPath.Fill = greenBrush;
        document.Add(rectPath);

        // Add an image using FitToWidth mode
        string imageFile = "data/sample.png";
        var imageRect = new RectangleF(100, 350, 300, 200);
        XpsPath imagePath = document.Utils.CreateImage(imageFile, imageRect, ImageMode.FitToWidth);
        document.Add(imagePath);

        // Save the XPS document
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
