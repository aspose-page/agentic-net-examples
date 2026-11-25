// Title: Add a transparent object using XpsPath combined with XpsPathGeometry of a hexagon
// Description: Load an XPS document, add a transparent object using XpsPath combined with XpsPathGeometry of a hexagon, then save.
// Category: Transparency
// Tags: aspose-page, dotnet, csharp, transparency, xps
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xps/working-with-transparency/
// Source: https://docs.aspose.com/page/net/xps/working-with-gradient/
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
        // Create a new XPS document (empty)
        var document = new XpsDocument();

        // Add a canvas to the active page
        XpsCanvas canvas = document.AddCanvas();

        // Create a regular inscribed hexagon geometry (6 sides) centered at (200,200) with radius 100
        XpsPathGeometry hexGeometry = document.Utils.CreateRegularInscribedNGon(6, new PointF(200, 200), 100f);

        // Create a path from the geometry
        XpsPath hexPath = document.CreatePath(hexGeometry);

        // Set a semi-transparent red fill (alpha 128 out of 255)
        hexPath.Fill = document.CreateSolidColorBrush(Color.FromArgb(128, 255, 0, 0));

        // No stroke
        hexPath.Stroke = null;

        // Add the path to the canvas
        canvas.Add(hexPath);

        // Save the XPS document
        string outputPath = "output.xps";
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
