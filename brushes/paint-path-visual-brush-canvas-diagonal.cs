// Title: Paint a path with a visual brush sourced from a canvas containing diagonal-line paths
// Description: Create an XPS document, paint a path with a visual brush sourced from a canvas containing diagonal-line paths, and save XPS output.
// Category: Brushes
// Tags: aspose-page, dotnet, csharp, brushes, xps, brush
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/aspose-page-for-net-19-6-release-notes/
// Source: https://docs.aspose.com/page/net/feature-list/
// Source: https://docs.aspose.com/page/net/xps/working-with-visual-brush/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.Drawing;
using Aspose.Page.XPS;
using Aspose.Page.XPS.XpsModel;

class Program
{
    static void Main()
    {
        // Create a new XPS document (contains a default page)
        XpsDocument doc = new XpsDocument();

        // Create a canvas that will hold diagonal lines (the visual brush source)
        XpsCanvas motif = doc.CreateCanvas();

        // First diagonal line
        XpsPath line1 = motif.AddPath(doc.CreatePathGeometry("M 0,0 L 100,100"));
        line1.Stroke = doc.CreateSolidColorBrush(Color.Black);
        line1.StrokeThickness = 2;

        // Second diagonal line
        XpsPath line2 = motif.AddPath(doc.CreatePathGeometry("M 0,100 L 100,0"));
        line2.Stroke = doc.CreateSolidColorBrush(Color.Black);
        line2.StrokeThickness = 2;

        // Create a visual brush from the canvas
        XpsVisualBrush visualBrush = doc.CreateVisualBrush(
            motif,
            new RectangleF(0, 0, 100, 100),   // viewbox
            new RectangleF(0, 0, 100, 100));  // viewport

        // Optionally set tiling (if supported)
        // visualBrush.TileMode = XpsTileMode.Tile;

        // Create a rectangle that will be filled with the visual brush
        XpsPath rectPath = doc.AddPath(
            doc.Utils.CreateRectangle(new RectangleF(150, 150, 300, 200)));
        rectPath.Fill = visualBrush;

        // Save the XPS document
        string outPath = "output.xps";
        doc.Save(outPath);
        Console.WriteLine($"Saved {outPath}");
    }
}
