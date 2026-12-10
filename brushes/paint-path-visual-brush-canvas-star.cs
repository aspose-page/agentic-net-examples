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

class Program
{
    static void Main()
    {
        // Create a new XPS document with a default page
        var document = new XpsDocument();

        // Create a canvas that will hold the star shape
        var starCanvas = document.CreateCanvas();

        // Create a star-like geometry (using a regular pentagon as a placeholder)
        var starGeometry = document.Utils.CreateRegularInscribedNGon(5, new PointF(0, 0), 50);
        var starPath = starCanvas.AddPath(starGeometry);
        var starBrush = document.CreateSolidColorBrush(Color.Yellow);
        starPath.Fill = starBrush;

        // Create a visual brush that uses the star canvas as its visual source
        var viewbox = new RectangleF(0, 0, 100, 100);
        var viewport = new RectangleF(0, 0, 200, 200);
        var visualBrush = document.CreateVisualBrush(starCanvas, viewbox, viewport);

        // Create a larger rectangle path and fill it with the visual brush
        var rectGeometry = document.Utils.CreateRectangle(new RectangleF(0, 0, 200, 200));
        var rectPath = document.AddPath(rectGeometry);
        rectPath.Fill = visualBrush;

        // Save the XPS document
        string outputPath = "output.xps";
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
