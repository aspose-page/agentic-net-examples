// Title: Set OpacityMask on a path containing a solid color brush
// Description: Load an XPS document, set OpacityMask on a path containing a solid color brush, then save.
// Category: Transparency
// Tags: aspose-page, dotnet, csharp, transparency, xps, brush
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xps/working-with-transparency/
// Source: https://docs.aspose.com/page/net/aspose-page-for-net-19-6-release-notes/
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
        // Load existing XPS document
        var doc = new XpsDocument("data/sample.xps");
        // Activate the first page (pages are 1‑based)
        doc.SelectActivePage(1);

        // Create a canvas to hold drawing elements
        XpsCanvas canvas = doc.AddCanvas();

        // Define a rectangle geometry
        XpsPathGeometry rectGeometry = doc.Utils.CreateRectangle(new RectangleF(100, 100, 200, 100));

        // Add the path to the canvas
        XpsPath path = canvas.AddPath(rectGeometry);

        // Create a solid color brush for the fill
        XpsSolidColorBrush fillBrush = doc.CreateSolidColorBrush(Color.Blue);
        path.Fill = fillBrush;

        // Create a semi‑transparent brush to use as an opacity mask
        XpsSolidColorBrush opacityMaskBrush = doc.CreateSolidColorBrush(Color.FromArgb(128, Color.White));
        // Set the opacity mask on the path
        path.OpacityMask = opacityMaskBrush;

        // Save the modified XPS document
        string outputPath = "output.xps";
        doc.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
