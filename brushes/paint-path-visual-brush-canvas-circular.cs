// Title: Paint a path with a visual brush sourced from a canvas containing circular-grid paths
// Description: Create an XPS document, paint a path with a visual brush sourced from a canvas containing circular-grid paths, and save XPS output.
// Category: Brushes
// Tags: aspose-page, dotnet, csharp, brushes, xps, brush
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/net/xps/working-with-visual-brush/
// Source: https://docs.aspose.com/net/feature-list/
// Source: https://docs.aspose.com/net/aspose-page-for-net-19-6-release-notes/
// Verified: compiled and executed successfully (evaluation)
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
        var page = document.Page;
        page.Width = 300;
        page.Height = 300;

        // Create a canvas that will hold the circular grid
        var gridCanvas = document.CreateCanvas();

        // Add several concentric circles to the grid canvas
        for (int i = 1; i <= 3; i++)
        {
            var radius = i * 40f;
            var ellipseGeom = document.Utils.CreateEllipse(new PointF(150f, 150f), radius, radius);
            var ellipsePath = gridCanvas.AddPath(ellipseGeom);
            ellipsePath.Stroke = document.CreateSolidColorBrush(Color.LightGray);
            ellipsePath.StrokeThickness = 1f;
        }

        // Create a visual brush that uses the grid canvas as its visual source
        var visualBrush = document.CreateVisualBrush(
            gridCanvas,
            new RectangleF(0f, 0f, page.Width, page.Height),
            new RectangleF(0f, 0f, page.Width, page.Height));

        // Create a rectangle that covers the whole page and fill it with the visual brush
        var rectGeom = document.Utils.CreateRectangle(new RectangleF(0f, 0f, page.Width, page.Height));
        var mainCanvas = document.AddCanvas();
        var rectPath = mainCanvas.AddPath(rectGeom);
        rectPath.Fill = visualBrush;

        // Save the XPS document
        const string outputPath = "output.xps";
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
