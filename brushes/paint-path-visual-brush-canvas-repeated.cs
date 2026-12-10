// Title: Paint a path with a visual brush sourced from a canvas containing repeated multi-page moti
// Description: Create an XPS document, paint a path with a visual brush sourced from a canvas containing repeated multi-page motif paths, and save XPS output.
// Category: Brushes
// Tags: aspose-page, dotnet, csharp, brushes, xps, page, brush
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-textures/
// Source: https://docs.aspose.com/page/net/aspose-page-for-net-19-6-release-notes/
// Source: https://docs.aspose.com/page/net/xps/working-with-visual-brush/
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

        // Prepare a canvas that will serve as the visual source for the brush
        var motifCanvas = document.CreateCanvas();

        // Create a simple motif: a grid of red circles
        int rows = 4;
        int cols = 4;
        float spacing = 30f;
        float radius = 10f;
        var redBrush = document.CreateSolidColorBrush(Color.Red);

        for (int i = 0; i < cols; i++)
        {
            for (int j = 0; j < rows; j++)
            {
                var center = new PointF(i * spacing + radius, j * spacing + radius);
                var circleGeom = document.Utils.CreateCircle(center, radius);
                var circlePath = motifCanvas.AddPath(circleGeom);
                circlePath.Fill = redBrush;
            }
        }

        // Define the visual brush using the motif canvas
        var viewBox = new RectangleF(0, 0, cols * spacing, rows * spacing);
        var viewport = new RectangleF(0, 0, cols * spacing, rows * spacing);
        var visualBrush = document.CreateVisualBrush(motifCanvas, viewBox, viewport);

        // Create a larger rectangle on the main page and fill it with the visual brush
        var rectGeom = document.Utils.CreateRectangle(new RectangleF(50, 50, 200, 200));
        var rectPath = document.AddPath(rectGeom);
        rectPath.Fill = visualBrush;
        rectPath.Stroke = document.CreateSolidColorBrush(Color.Black);
        rectPath.StrokeThickness = 1f;

        // Save the XPS document
        string outputPath = "output.xps";
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
