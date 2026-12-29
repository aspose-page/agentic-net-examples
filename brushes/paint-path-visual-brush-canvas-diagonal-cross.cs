// Title: Paint a path with a visual brush sourced from a canvas containing diagonal-cross paths
// Description: Create an XPS document, paint a path with a visual brush sourced from a canvas containing diagonal-cross paths, and save XPS output.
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
using Aspose.Page.XPS.Presentation.Pdf;

class Program
{
    static void Main()
    {
        // Create a new XPS document (contains a default page)
        var document = new XpsDocument();

        // Build a canvas that will serve as the visual content for the brush
        var motifCanvas = document.CreateCanvas();

        // First diagonal line
        var line1 = motifCanvas.AddPath(document.CreatePathGeometry("M 0,0 L 100,100"));
        line1.Stroke = document.CreateSolidColorBrush(Color.Black);
        line1.StrokeThickness = 2f;

        // Second diagonal line (cross)
        var line2 = motifCanvas.AddPath(document.CreatePathGeometry("M 0,100 L 100,0"));
        line2.Stroke = document.CreateSolidColorBrush(Color.Black);
        line2.StrokeThickness = 2f;

        // Create a visual brush from the motif canvas
        var viewbox = new RectangleF(0, 0, 100, 100);
        var viewport = new RectangleF(0, 0, 100, 100);
        var visualBrush = document.CreateVisualBrush(motifCanvas, viewbox, viewport);
        // Repeat the motif across the filled area
        visualBrush.TileMode = XpsTileMode.Tile;

        // Add a canvas to the active page to hold the filled shape
        var mainCanvas = document.AddCanvas();

        // Create a rectangle path that will be filled with the visual brush
        var rectPath = mainCanvas.AddPath(document.CreatePathGeometry("M 0,0 L 300,0 L 300,300 L 0,300 Z"));
        rectPath.Fill = visualBrush;

        // Save the XPS document
        string outputPath = "output.xps";
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
