// Title: Add a transparent XpsPath using geometry cloned from a polygon
// Description: Load an XPS document, add a transparent XpsPath using geometry cloned from a polygon, then save.
// Category: Transparency
// Tags: aspose-page, dotnet, csharp, transparency, xps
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
        string inputPath = "input.xps";
        string outputPath = "output.xps";

        // Ensure an input XPS exists; create a simple one if missing.
        if (!System.IO.File.Exists(inputPath))
        {
            var tempDoc = new XpsDocument();
            tempDoc.AddPage(); // default page
            tempDoc.Save(inputPath);
        }

        // Load the existing XPS document.
        var document = new XpsDocument(inputPath);

        // Create a polygon geometry (regular inscribed pentagon).
        var polygon = document.Utils.CreateRegularInscribedNGon(
            5,                     // number of sides
            new PointF(200, 200), // center
            100);                  // radius

        // Clone the geometry.
        var clonedGeometry = polygon.Clone();

        // Add the cloned geometry as a path to the document.
        var path = document.AddPath(clonedGeometry);

        // Create a semi‑transparent solid color brush.
        var transparentBrush = document.CreateSolidColorBrush(Color.FromArgb(128, Color.Blue));

        // Apply the brush as the fill of the path.
        path.Fill = transparentBrush;

        // Save the modified XPS document.
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
