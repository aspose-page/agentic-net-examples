// Title: Create XpsImageBrush with image source
// Description: Create a new XPS document, create XpsImageBrush with image source, set tile mode to None, apply to XpsPath, and save.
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
        // Create a new empty XPS document (default page is added)
        var document = new XpsDocument();

        // Create an image brush from a sample image
        var viewBox = new RectangleF(0, 0, 200, 200);
        var viewPort = new RectangleF(0, 0, 200, 200);
        var imageBrush = document.CreateImageBrush("data/sample.png", viewBox, viewPort);
        // TileMode defaults to None, satisfying the requirement

        // Create a rectangle geometry
        var rect = new RectangleF(0, 0, 200, 200);
        XpsPathGeometry rectGeometry = document.Utils.CreateRectangle(rect);

        // Add the path to the document and apply the image brush as its fill
        XpsPath rectPath = document.AddPath(rectGeometry);
        rectPath.Fill = imageBrush;

        // Save the XPS document
        string outputPath = "output.xps";
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
