// Title: Set OpacityMask on a path containing a solid color brush
// Description: Load an XPS document, set OpacityMask on a path containing a solid color brush, then save.
// Category: Transparency
// Tags: aspose-page, dotnet, csharp, transparency, xps, brush
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xps/working-with-transparency/
// Source: https://docs.aspose.com/page/net/aspose-page-for-net-19-6-release-notes/
// Source: https://docs.aspose.com/page/net/feature-list/
// Verified: compiled and executed successfully (licensed)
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
        var canvas = document.AddCanvas();

        // Create a solid color brush for the fill
        var fillBrush = document.CreateSolidColorBrush(Color.Blue);

        // Create a rectangle geometry (x=100, y=100, width=200, height=100)
        var rectGeometry = document.Utils.CreateRectangle(new RectangleF(100, 100, 200, 100));

        // Add the path to the canvas using the rectangle geometry
        var path = canvas.AddPath(rectGeometry);
        path.Fill = fillBrush;

        // Create a semi‑transparent solid color brush to use as an opacity mask
        var maskBrush = document.CreateSolidColorBrush(Color.FromArgb(128, 255, 255, 255));

        // Apply the opacity mask to the path
        path.OpacityMask = maskBrush;

        // Save the XPS document
        string outputPath = "output.xps";
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
