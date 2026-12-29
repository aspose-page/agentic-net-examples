// Title: Paint a path with a visual brush sourced from a canvas containing diamond paths
// Description: Create an XPS document, paint a path with a visual brush sourced from a canvas containing diamond paths, and save XPS output.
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
        // Create a new XPS document with a default page
        var doc = new XpsDocument();

        // Create a canvas that will hold the diamond motif
        XpsCanvas motifCanvas = doc.CreateCanvas();

        // Define a diamond shape using path geometry
        var diamondGeometry = doc.CreatePathGeometry("M 0,0 L 30,15 L 0,30 L -30,15 Z");
        var diamondPath = motifCanvas.AddPath(diamondGeometry);
        diamondPath.Fill = doc.CreateSolidColorBrush(Color.Cyan);

        // Create a visual brush from the canvas motif
        var viewbox = new RectangleF(0, 0, 60, 30);
        var viewport = new RectangleF(0, 0, 60, 30);
        XpsVisualBrush visualBrush = doc.CreateVisualBrush(motifCanvas, viewbox, viewport);
        visualBrush.TileMode = XpsTileMode.Tile;

        // Create a larger rectangle path and fill it with the visual brush
        var rectGeometry = doc.CreatePathGeometry("M 100,100 L 500,100 L 500,400 L 100,400 Z");
        var rectPath = doc.AddPath(rectGeometry);
        rectPath.Fill = visualBrush;

        // Save the XPS document
        string outputPath = "output.xps";
        doc.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
