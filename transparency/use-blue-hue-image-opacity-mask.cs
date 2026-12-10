// Title: Use a blue‑hue image as opacity mask for a rectangular path
// Description: Load an XPS document, use a blue‑hue image as opacity mask for a rectangular path, then save.
// Category: Transparency
// Tags: aspose-page, dotnet, csharp, transparency, xps, image
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xps/working-with-transparency/
// Source: https://docs.aspose.com/page/net/ps/working-with-clips/
// Source: https://docs.aspose.com/page/net/xps/working-with-images/
// Verified: compiled and executed successfully (licensed)
using System;
using System.Drawing;
using Aspose.Page.XPS;
using Aspose.Page.XPS.XpsModel;

class Program
{
    static void Main()
    {
        // Create a new XPS document
        var document = new XpsDocument();

        // Add a page to the document
        XpsPage page = document.AddPage();

        // Define a rectangle geometry
        RectangleF rect = new RectangleF(100, 100, 300, 200);
        XpsPathGeometry rectGeometry = document.Utils.CreateRectangle(rect);

        // Create a path for the rectangle and add it to the document (active page)
        XpsPath rectPath = document.AddPath(rectGeometry);
        rectPath.Fill = document.CreateSolidColorBrush(Color.Red);

        // Create an image brush to be used as opacity mask (blue‑hue image)
        string imagePath = "data/sample.png";
        XpsImageBrush maskBrush = document.CreateImageBrush(imagePath, rect, rect);

        // Apply the opacity mask to the rectangle path
        rectPath.OpacityMask = maskBrush;

        // Save the XPS document
        string outputPath = "output.xps";
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
