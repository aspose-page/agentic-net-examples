// Title: Configure the image brush viewbox
// Description: Create an XPS document, configure the image brush viewbox and viewport, and save the XPS file.
// Category: Images
// Tags: aspose-page, dotnet, csharp, images, xps, image, brush
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/aspose-page-for-net-19-6-release-notes/
// Source: https://docs.aspose.com/page/net/xps/working-with-images/
// Source: https://docs.aspose.com/page/net/feature-list/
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

        // Path to the source image (must exist in the data folder)
        string imagePath = "data/sample.jpg";

        // Define viewbox and viewport rectangles
        RectangleF viewbox = new RectangleF(0, 0, 150, 84);          // portion of the image to use
        RectangleF viewport = new RectangleF(50, 50, 300, 168);    // where and how large the image appears

        // Create an image brush with the specified viewbox and viewport
        XpsImageBrush imageBrush = document.CreateImageBrush(imagePath, viewbox, viewport);

        // Create a rectangle geometry that will be filled with the image brush
        RectangleF rect = new RectangleF(50, 50, 300, 168);
        var path = canvas.AddPath(document.Utils.CreateRectangle(rect));
        path.Fill = imageBrush;

        // Save the XPS document
        string outputPath = "output.xps";
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
