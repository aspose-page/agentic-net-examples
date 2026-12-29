// Title: Paint a path with a visual brush sourced from a canvas containing diagonal-grid paths
// Description: Create an XPS document, paint a path with a visual brush sourced from a canvas containing diagonal-grid paths, and save XPS output.
// Category: Brushes
// Tags: aspose-page, dotnet, csharp, brushes, xps, brush
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xps/working-with-visual-brush/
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
        // Create a new XPS document with a default page
        var doc = new XpsDocument();

        // Create a canvas that will hold the diagonal grid motif
        XpsCanvas motifCanvas = doc.CreateCanvas();

        // Define the size of a single tile
        const float tileSize = 20f;

        // Add diagonal lines to the canvas to form an X shape
        motifCanvas.AddPath(doc.CreatePathGeometry($"M 0,0 L {tileSize},{tileSize}"));
        motifCanvas.AddPath(doc.CreatePathGeometry($"M {tileSize},0 L 0,{tileSize}"));

        // Create a visual brush from the canvas, set viewbox and viewport to the tile size
        XpsVisualBrush visualBrush = doc.CreateVisualBrush(
            motifCanvas,
            new RectangleF(0, 0, tileSize, tileSize),
            new RectangleF(0, 0, tileSize, tileSize));

        // Tile the brush across the filled area
        visualBrush.TileMode = XpsTileMode.Tile;

        // Create a large rectangle path that will be filled with the visual brush
        const float rectSize = 200f;
        var rectPath = doc.AddPath(doc.CreatePathGeometry($"M 0,0 L {rectSize},0 L {rectSize},{rectSize} L 0,{rectSize} Z"));
        rectPath.Fill = visualBrush;

        // Save the XPS document
        string outputPath = "output.xps";
        doc.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
