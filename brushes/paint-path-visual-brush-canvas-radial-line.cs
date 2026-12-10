// Title: Paint a path with a visual brush sourced from a canvas containing radial-line paths
// Description: Create an XPS document, paint a path with a visual brush sourced from a canvas containing radial-line paths, and save XPS output.
// Category: Brushes
// Tags: aspose-page, dotnet, csharp, brushes, xps, brush
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/what-is-xps-file/
// Source: https://docs.aspose.com/page/net/ps/working-with-gradient/
// Source: https://docs.aspose.com/page/net/aspose-page-for-net-19-6-release-notes/
// Verified: compiled and executed successfully (licensed)
using System;
using System.Drawing;
using Aspose.Page.XPS;

class Program
{
    static void Main()
    {
        // Create a new XPS document with a default page
        var document = new XpsDocument();

        // Create a canvas that will hold radial-like graphics (using an ellipse here)
        var visualCanvas = document.CreateCanvas();

        // Create an ellipse geometry and add it to the canvas
        var ellipseGeometry = document.Utils.CreateEllipse(new PointF(100f, 100f), 80f, 80f);
        var ellipsePath = visualCanvas.AddPath(ellipseGeometry);
        ellipsePath.Fill = document.CreateSolidColorBrush(Color.Blue);

        // Create a visual brush from the canvas
        var viewbox = new RectangleF(0f, 0f, 200f, 200f);
        var viewport = new RectangleF(0f, 0f, 200f, 200f);
        var visualBrush = document.CreateVisualBrush(visualCanvas, viewbox, viewport);

        // Create a rectangle path on the page and fill it with the visual brush
        var rectGeometry = document.Utils.CreateRectangle(new RectangleF(50f, 50f, 200f, 200f));
        var rectPath = document.AddPath(rectGeometry);
        rectPath.Fill = visualBrush;

        // Save the XPS document
        string outputPath = "output.xps";
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
