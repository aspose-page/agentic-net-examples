// Title: Paint a path with a visual brush sourced from a canvas containing custom-star paths
// Description: Create an XPS document, paint a path with a visual brush sourced from a canvas containing custom-star paths, and save XPS output.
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
using Aspose.Page.XPS.Presentation.Pdf;

class Program
{
    static void Main()
    {
        // Create a new XPS document with a default page
        var document = new XpsDocument();

        // Optionally set page size
        var page = document.Page;
        page.Width = 600;
        page.Height = 800;

        // Create a canvas that will hold the star shape
        var starCanvas = document.CreateCanvas();

        // Create a regular inscribed pentagon (used here as a simple star-like shape)
        var starGeometry = document.Utils.CreateRegularInscribedNGon(5, new PointF(50, 50), 40);
        var starPath = starCanvas.AddPath(starGeometry);
        starPath.Fill = document.CreateSolidColorBrush(Color.Yellow);
        starPath.Stroke = document.CreateSolidColorBrush(Color.Black);
        starPath.StrokeThickness = 1;

        // Create a visual brush using the canvas as the visual source
        var visualBrush = document.CreateVisualBrush(
            starCanvas,
            new RectangleF(0, 0, 100, 100),   // viewbox
            new RectangleF(0, 0, 100, 100)); // viewport

        // Create a rectangle on the page and fill it with the visual brush
        var rectGeometry = document.Utils.CreateRectangle(new RectangleF(150, 200, 300, 300));
        var rectPath = document.AddPath(rectGeometry);
        rectPath.Fill = visualBrush;
        rectPath.Stroke = document.CreateSolidColorBrush(Color.Gray);
        rectPath.StrokeThickness = 2;

        // Save the XPS document
        string outputPath = "output.xps";
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
