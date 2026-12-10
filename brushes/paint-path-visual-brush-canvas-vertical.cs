// Title: Paint a path with a visual brush sourced from a canvas containing vertical-line paths
// Description: Create an XPS document, paint a path with a visual brush sourced from a canvas containing vertical-line paths, and save XPS output.
// Category: Brushes
// Tags: aspose-page, dotnet, csharp, brushes, xps, brush
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/aspose-page-for-net-19-6-release-notes/
// Source: https://docs.aspose.com/page/net/xps/working-with-visual-brush/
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

        // Create a canvas that will serve as the visual source for the visual brush
        var visualCanvas = document.CreateCanvas();

        // Define vertical line parameters
        float lineHeight = 200f;
        float lineWidth = 2f;
        float spacing = 20f;
        int lineCount = 5;

        // Add vertical line shapes (thin rectangles) to the visual canvas
        for (int i = 0; i < lineCount; i++)
        {
            float x = i * spacing;
            var rect = new RectangleF(x, 0, lineWidth, lineHeight);
            var lineGeometry = document.Utils.CreateRectangle(rect);
            var linePath = visualCanvas.AddPath(lineGeometry);
            linePath.Stroke = document.CreateSolidColorBrush(Color.Black);
        }

        // Create a visual brush using the canvas as its visual content
        var viewBox = new RectangleF(0, 0, lineCount * spacing, lineHeight);
        var viewport = new RectangleF(0, 0, lineCount * spacing, lineHeight);
        var visualBrush = document.CreateVisualBrush(visualCanvas, viewBox, viewport);

        // Create a rectangle path that will be filled with the visual brush
        var fillRect = new RectangleF(0, 0, lineCount * spacing, lineHeight);
        var fillGeometry = document.Utils.CreateRectangle(fillRect);
        var fillPath = document.AddPath(fillGeometry);
        fillPath.Fill = visualBrush;

        // Save the XPS document
        string outputPath = "output.xps";
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
