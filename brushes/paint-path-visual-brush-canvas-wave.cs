// Title: Paint a path with a visual brush sourced from a canvas containing wave paths
// Description: Create an XPS document, paint a path with a visual brush sourced from a canvas containing wave paths, and save XPS output.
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
        var document = new XpsDocument();

        // Create a canvas that will hold the wave motif
        XpsCanvas motifCanvas = document.CreateCanvas();

        // Define a wave path using cubic Bezier curve
        XpsPathGeometry waveGeometry = document.CreatePathGeometry("M 0,50 C 25,0 75,100 100,50");
        XpsPath wavePath = motifCanvas.AddPath(waveGeometry);
        wavePath.Stroke = document.CreateSolidColorBrush(Color.Blue);
        wavePath.StrokeThickness = 2f;

        // Create a visual brush from the canvas
        var viewbox = new RectangleF(0, 0, 100, 100);
        var viewport = new RectangleF(0, 0, 100, 100);
        XpsVisualBrush visualBrush = document.CreateVisualBrush(motifCanvas, viewbox, viewport);

        // Create a rectangle that will be filled with the visual brush
        XpsPathGeometry rectGeometry = document.CreatePathGeometry("M 50,50 L 450,50 L 450,350 L 50,350 Z");
        XpsPath rectPath = document.AddPath(rectGeometry);
        rectPath.Fill = visualBrush;

        // Save the XPS document
        string outputPath = "output.xps";
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
