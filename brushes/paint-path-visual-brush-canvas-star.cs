// Title: Paint a path with a visual brush sourced from a canvas containing star paths
// Description: Create an XPS document, paint a path with a visual brush sourced from a canvas containing star paths, and save XPS output.
// Category: Brushes
// Tags: aspose-page, dotnet, csharp, brushes, xps, brush
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/feature-list/
// Source: https://docs.aspose.com/page/net/aspose-page-for-net-19-6-release-notes/
// Source: https://docs.aspose.com/page/net/xps/working-with-visual-brush/
// Verified: compiled and executed successfully (licensed)
using System;
using System.Drawing;
using Aspose.Page.XPS;
using Aspose.Page.XPS.XpsModel;
using Aspose.Page.XPS.Presentation.Pdf;

class Program
{
    static void Main()
    {
        // Create a new XPS document with a default page
        var doc = new XpsDocument();

        // Build a canvas that contains a star shape
        XpsCanvas starCanvas = doc.CreateCanvas();

        // Star path geometry (10-point star)
        var starGeometry = doc.CreatePathGeometry("M 25,0 L 31,18 L 50,18 L 35,29 L 41,47 L 25,36 L 9,47 L 15,29 L 0,18 L 19,18 Z");
        var starPath = starCanvas.AddPath(starGeometry);
        starPath.Fill = doc.CreateSolidColorBrush(Color.Gold);

        // Create a visual brush from the canvas
        var viewbox = new RectangleF(0, 0, 50, 50);
        var viewport = new RectangleF(0, 0, 60, 60);
        XpsVisualBrush visualBrush = doc.CreateVisualBrush(starCanvas, viewbox, viewport);
        visualBrush.TileMode = XpsTileMode.Tile;

        // Create a larger rectangle and fill it with the visual brush
        var rectGeometry = doc.CreatePathGeometry("M 50,50 L 450,50 L 450,350 L 50,350 Z");
        var rectPath = doc.AddPath(rectGeometry);
        rectPath.Fill = visualBrush;

        // Save the XPS document
        string outputPath = "output.xps";
        doc.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
