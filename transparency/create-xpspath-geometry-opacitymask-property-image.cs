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
        // Load existing XPS document
        var doc = new XpsDocument("data/sample.xps");
        // Activate first page (pages are 1‑based)
        doc.SelectActivePage(1);

        // Create a rectangle geometry
        var rect = new RectangleF(100, 100, 200, 200);
        var geometry = doc.Utils.CreateRectangle(rect);

        // Create a path from the geometry and fill it with a solid color
        var path = doc.CreatePath(geometry);
        path.Fill = doc.CreateSolidColorBrush(Color.FromArgb(255, 0, 0, 255));

        // Create an image to use as opacity mask
        var maskImagePath = doc.Utils.CreateImage(
            "data/sample.transparent.png",
            new RectangleF(0, 0, 200, 200),
            ImageMode.FitToBox);

        // Set the opacity mask on the path using the brush from the image path
        path.OpacityMask = maskImagePath.Fill;

        // Add the path and the mask image to the active page
        doc.Add(path);
        doc.Add(maskImagePath);

        // Save the modified XPS document
        string outPath = "output.xps";
        doc.Save(outPath);
        Console.WriteLine($"Saved {outPath}");
    }
}
