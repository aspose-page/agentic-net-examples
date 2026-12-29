// Title: Apply an image opacity mask creating a vignette effect on a path
// Description: Load an XPS document, apply an image opacity mask creating a vignette effect on a path, then save.
// Category: Transparency
// Tags: aspose-page, dotnet, csharp, transparency, xps, image
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xps/working-with-transparency/
// Source: https://docs.aspose.com/page/net/xps/working-with-images/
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
        string inputPath = "data/sample.xps";
        string maskImagePath = "data/sample.transparent.png";
        string outputPath = "output.xps";

        // Load the XPS document
        var document = new XpsDocument(inputPath);
        // Select the first page (1‑based)
        var page = document.SelectActivePage(1);

        // Create a rectangle geometry covering the whole page
        var rect = new RectangleF(0, 0, page.Width, page.Height);
        var rectGeometry = document.Utils.CreateRectangle(rect);

        // Create a canvas and add the rectangle path
        var canvas = document.AddCanvas();
        var path = canvas.AddPath(rectGeometry);

        // Fill the path with a solid color (white)
        path.Fill = document.CreateSolidColorBrush(Color.White);

        // Create an image brush from the mask image
        var viewbox = new RectangleF(0, 0, page.Width, page.Height);
        var viewport = new RectangleF(0, 0, page.Width, page.Height);
        var imageBrush = document.CreateImageBrush(maskImagePath, viewbox, viewport);

        // Apply the image brush as an opacity mask to create a vignette effect
        path.OpacityMask = imageBrush;

        // Save the modified XPS document
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
