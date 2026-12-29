// Title: Apply OpacityMask to a path representing a logo
// Description: Load an XPS document, apply OpacityMask to a path representing a logo, then save.
// Category: Transparency
// Tags: aspose-page, dotnet, csharp, transparency, xps
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xps/working-with-transparency/
// Source: https://docs.aspose.com/page/net/xps/working-with-images/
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
        // Load existing XPS document
        var doc = new XpsDocument("data/sample.xps");

        // Activate the first page (page numbers are 1‑based)
        doc.SelectActivePage(1);

        // Create a rectangle geometry that will act as the logo
        var rect = new RectangleF(100f, 100f, 200f, 100f);
        XpsPathGeometry geometry = doc.Utils.CreateRectangle(rect);

        // Add the rectangle as a path to the active page
        XpsPath path = doc.AddPath(geometry);

        // Fill the rectangle with a solid color
        path.Fill = doc.CreateSolidColorBrush(Color.Blue);

        // Apply an opacity mask (semi‑transparent white) to the path
        path.OpacityMask = doc.CreateSolidColorBrush(Color.FromArgb(128, Color.White));

        // Save the modified document
        string outputPath = "output.xps";
        doc.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
