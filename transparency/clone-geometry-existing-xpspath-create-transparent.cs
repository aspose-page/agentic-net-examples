// Title: Clone geometry from an existing XpsPath to create a transparent path
// Description: Load an XPS document, clone geometry from an existing XpsPath to create a transparent path, then save.
// Category: Transparency
// Tags: aspose-page, dotnet, csharp, transparency, xps
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xps/working-with-transparency/
// Source: https://docs.aspose.com/page/net/xps/working-with-images/
// Source: https://docs.aspose.com/page/net/xps/working-with-gradient/
// Verified: compiled and executed successfully (licensed)
using System;
using System.Drawing;
using Aspose.Page.XPS;

class Program
{
    static void Main()
    {
        // Load existing XPS document
        var doc = new XpsDocument("data/sample.xps");
        // Ensure the first page is active (pages are 1‑based)
        doc.SelectActivePage(1);

        // Create a solid rectangle geometry using utils
        var rectGeometry = doc.Utils.CreateRectangle(new RectangleF(100, 100, 200, 150));

        // Add the original rectangle path (opaque blue) to the page
        var originalPath = doc.AddPath(rectGeometry);
        originalPath.Fill = doc.CreateSolidColorBrush(Color.Blue);

        // Clone the geometry from the original path
        var clonedGeometry = originalPath.Data.Clone();

        // Add a new path with the cloned geometry and set a semi‑transparent fill
        var transparentPath = doc.AddPath(clonedGeometry);
        transparentPath.Fill = doc.CreateSolidColorBrush(Color.FromArgb(128, Color.Red));

        // Save the modified document
        string outputPath = "output.xps";
        doc.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
