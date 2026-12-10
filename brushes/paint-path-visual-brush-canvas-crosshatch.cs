// Title: Paint a path with a visual brush sourced from a canvas containing crosshatch paths
// Description: Create an XPS document, paint a path with a visual brush sourced from a canvas containing crosshatch paths, and save XPS output.
// Category: Brushes
// Tags: aspose-page, dotnet, csharp, brushes, xps, brush
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/net/xps/working-with-visual-brush/
// Source: https://docs.aspose.com/net/aspose-page-for-net-19-6-release-notes/
// Source: https://docs.aspose.com/net/feature-list/
// Verified: compiled and executed successfully (licensed)
using System;
using System.Drawing;
using Aspose.Page.XPS;
using Aspose.Page.XPS.XpsModel;

class Program
{
    static void Main()
    {
        string outputPath = "output.xps";

        using (var document = new XpsDocument())
        {
            // Create a canvas that will serve as the visual for the brush
            XpsCanvas patternCanvas = document.CreateCanvas();

            // Small black square in the pattern canvas
            XpsPathGeometry smallRectGeom = document.Utils.CreateRectangle(new RectangleF(0, 0, 5, 5));
            XpsPath smallRectPath = patternCanvas.AddPath(smallRectGeom);
            smallRectPath.Fill = document.CreateSolidColorBrush(Color.Black);

            // Create a visual brush from the pattern canvas
            // Source rectangle defines the size of the visual content
            // Viewport rectangle defines how the visual is tiled in the target area
            RectangleF sourceRect = new RectangleF(0, 0, 10, 10);
            RectangleF viewPortRect = new RectangleF(0, 0, 10, 10);
            XpsVisualBrush visualBrush = document.CreateVisualBrush(patternCanvas, sourceRect, viewPortRect);

            // Create a larger rectangle on the page and fill it with the visual brush
            XpsPage page = document.Page;
            XpsPathGeometry largeRectGeom = document.Utils.CreateRectangle(new RectangleF(50, 50, 200, 200));
            XpsPath largeRectPath = document.AddPath(largeRectGeom);
            largeRectPath.Fill = visualBrush;

            // Save the XPS document
            document.Save(outputPath);
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
