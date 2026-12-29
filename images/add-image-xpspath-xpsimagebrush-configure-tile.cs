// Title: Add an image using XpsPath with XpsImageBrush
// Description: Create a new XPS document, add an image using XpsPath with XpsImageBrush, configure tile mode to None, and save.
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
        // Create a new XPS document (contains a default page)
        var document = new XpsDocument();

        // Load an image from the provided sample folder
        string imagePath = "data/sample.jpg";
        XpsImage xpsImage = document.CreateImage(imagePath);

        // Define source rectangle (portion of the image) and destination rectangle (where it will be drawn)
        RectangleF sourceRect = new RectangleF(0, 0, 100, 100);
        RectangleF destRect = new RectangleF(0, 0, 200, 200);

        // Create an image brush with TileMode set to None
        XpsImageBrush imageBrush = document.CreateImageBrush(xpsImage, sourceRect, destRect);
        imageBrush.TileMode = XpsTileMode.None;

        // Create a rectangle geometry
        XpsPathGeometry rectGeometry = document.Utils.CreateRectangle(destRect);

        // Create a path from the geometry and assign the image brush as fill
        XpsPath rectPath = document.AddPath(rectGeometry);
        rectPath.Fill = imageBrush;

        // Save the XPS document
        string outputPath = "output.xps";
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
