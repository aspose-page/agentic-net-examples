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
        // Create a new empty XPS document with a default page
        var doc = new XpsDocument();

        // Set page size (optional)
        doc.Page.Width = 600f;
        doc.Page.Height = 800f;

        // Create a canvas that will hold the grid
        XpsCanvas gridCanvas = doc.CreateCanvas();

        // Define grid spacing
        float spacing = 50f;
        float maxX = doc.Page.Width;
        float maxY = doc.Page.Height;

        // Create a light gray brush for grid lines
        XpsSolidColorBrush lineBrush = doc.CreateSolidColorBrush(Color.LightGray);

        // Add vertical lines to the canvas
        for (float x = 0; x <= maxX; x += spacing)
        {
            var vLineGeom = doc.CreatePathGeometry($"M {x},0 L {x},{maxY}");
            var vLinePath = gridCanvas.AddPath(vLineGeom);
            vLinePath.Stroke = lineBrush;
            vLinePath.StrokeThickness = 0.5f;
        }

        // Add horizontal lines to the canvas
        for (float y = 0; y <= maxY; y += spacing)
        {
            var hLineGeom = doc.CreatePathGeometry($"M 0,{y} L {maxX},{y}");
            var hLinePath = gridCanvas.AddPath(hLineGeom);
            hLinePath.Stroke = lineBrush;
            hLinePath.StrokeThickness = 0.5f;
        }

        // Create a visual brush from the canvas
        var viewBox = new RectangleF(0, 0, maxX, maxY);
        var viewport = new RectangleF(0, 0, maxX, maxY);
        XpsVisualBrush visualBrush = doc.CreateVisualBrush(gridCanvas, viewBox, viewport);

        // Create a rectangle that will be filled with the visual brush
        var rectGeom = doc.CreatePathGeometry($"M 0,0 L {maxX},0 L {maxX},{maxY} L 0,{maxY} Z");
        XpsPath rectPath = doc.AddPath(rectGeom);
        rectPath.Fill = visualBrush;

        // Save the XPS document
        string outputPath = "output.xps";
        doc.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
