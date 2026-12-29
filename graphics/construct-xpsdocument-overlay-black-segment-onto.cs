// Title: Construct an XpsDocument
// Description: Construct an XpsDocument, overlay a black segment onto the existing sector, and save combined.xps.
// Category: Graphics
// Tags: aspose-page, dotnet, csharp, graphics, xps
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xps/working-with-images/
// Source: https://docs.aspose.com/page/net/xps/working-with-gradient/
// Source: https://docs.aspose.com/page/net/merge/xps/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.Drawing;
using Aspose.Page.XPS;
using Aspose.Page.XPS.XpsModel;

class Program
{
    static void Main()
    {
        // Create a new empty XPS document
        var document = new XpsDocument();

        // Add a canvas to the active page
        XpsCanvas canvas = document.AddCanvas();

        // Create a base rectangle (blue)
        XpsPathGeometry baseRectGeom = document.Utils.CreateRectangle(new RectangleF(100f, 100f, 200f, 200f));
        XpsPath baseRect = canvas.AddPath(baseRectGeom);
        baseRect.Fill = document.CreateSolidColorBrush(Color.Blue);

        // Overlay a black segment (thin rectangle) on top of the base rectangle
        XpsPathGeometry overlayRectGeom = document.Utils.CreateRectangle(new RectangleF(150f, 150f, 100f, 10f));
        XpsPath overlayRect = canvas.AddPath(overlayRectGeom);
        overlayRect.Fill = document.CreateSolidColorBrush(Color.Black);

        // Save the combined XPS document
        string outputPath = "combined.xps";
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
