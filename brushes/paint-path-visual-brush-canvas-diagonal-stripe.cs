// Title: Paint a path with a visual brush sourced from a canvas containing diagonal-stripe paths
// Description: Create an XPS document, paint a path with a visual brush sourced from a canvas containing diagonal-stripe paths, and save XPS output.
// Category: Brushes
// Tags: aspose-page, dotnet, csharp, brushes, xps, brush
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xps/working-with-gradient/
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
        var document = new XpsDocument();

        // Create a canvas that will hold the diagonal stripe motif
        XpsCanvas motifCanvas = document.CreateCanvas();

        // Define a diagonal stripe path geometry and add it to the motif canvas
        // First stripe
        var stripe1 = motifCanvas.AddPath(document.CreatePathGeometry("M 0,0 L 100,100"));
        stripe1.Stroke = document.CreateSolidColorBrush(Color.Black);
        stripe1.StrokeThickness = 2;

        // Second stripe (offset)
        var stripe2 = motifCanvas.AddPath(document.CreatePathGeometry("M 0,20 L 80,100"));
        stripe2.Stroke = document.CreateSolidColorBrush(Color.Black);
        stripe2.StrokeThickness = 2;

        // Create a visual brush from the motif canvas
        var viewBox = new RectangleF(0, 0, 100, 100);
        var viewport = new RectangleF(0, 0, 100, 100);
        XpsVisualBrush visualBrush = document.CreateVisualBrush(motifCanvas, viewBox, viewport);
        visualBrush.TileMode = XpsTileMode.Tile;

        // Create a rectangle path that will be filled with the visual brush
        var rectGeometry = document.Utils.CreateRectangle(new RectangleF(50, 50, 300, 300));
        var rectPath = document.AddPath(rectGeometry);
        rectPath.Fill = visualBrush;

        // Save the XPS document
        string outputPath = "output.xps";
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
