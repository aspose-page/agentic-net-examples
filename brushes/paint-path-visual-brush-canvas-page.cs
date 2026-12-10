// Title: Paint a path with a visual brush sourced from a canvas containing new-page grid paths
// Description: Create an XPS document, paint a path with a visual brush sourced from a canvas containing new-page grid paths, and save XPS output.
// Category: Brushes
// Tags: aspose-page, dotnet, csharp, brushes, xps, page, brush
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xps/working-with-visual-brush/
// Source: https://docs.aspose.com/page/net/aspose-page-for-net-19-6-release-notes/
// Source: https://docs.aspose.com/page/net/feature-list/
// Verified: compiled and executed successfully (licensed)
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

        // Create a canvas that will serve as the visual source (grid)
        XpsCanvas gridCanvas = document.CreateCanvas();

        // Define a small rectangle to act as a grid cell
        XpsPathGeometry gridRectGeom = document.Utils.CreateRectangle(new RectangleF(0, 0, 20, 20));
        XpsPath gridRectPath = gridCanvas.AddPath(gridRectGeom);
        gridRectPath.Fill = document.CreateSolidColorBrush(Color.LightGray);
        gridRectPath.Stroke = document.CreateSolidColorBrush(Color.Black);
        gridRectPath.StrokeThickness = 0.5f;

        // Create a visual brush using the grid canvas
        XpsVisualBrush visualBrush = document.CreateVisualBrush(
            gridCanvas,
            new RectangleF(0, 0, 20, 20),   // viewbox (source)
            new RectangleF(0, 0, 20, 20)    // viewport (target)
        );

        // Add a canvas to the active page and draw a larger rectangle filled with the visual brush
        XpsCanvas mainCanvas = document.AddCanvas();
        XpsPathGeometry bigRectGeom = document.Utils.CreateRectangle(new RectangleF(0, 0, 200, 200));
        XpsPath bigRectPath = mainCanvas.AddPath(bigRectGeom);
        bigRectPath.Fill = visualBrush;
        bigRectPath.Stroke = document.CreateSolidColorBrush(Color.Blue);
        bigRectPath.StrokeThickness = 1f;

        // Save the XPS document
        string outputPath = "output.xps";
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
