// Title: Paint a path with a visual brush sourced from a canvas containing multiple distinct motif 
// Description: Create an XPS document, paint a path with a visual brush sourced from a canvas containing multiple distinct motif paths, and save XPS output.
// Category: Brushes
// Tags: aspose-page, dotnet, csharp, brushes, xps, brush
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/net/aspose-page-for-net-19-6-release-notes/
// Source: https://docs.aspose.com/net/feature-list/
// Source: https://docs.aspose.com/net/ps/working-with-textures/
// Verified: compiled and executed successfully (evaluation)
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
        var page = document.Page;
        page.Width = 600;
        page.Height = 800;

        // Create a canvas that will hold multiple motif paths
        var motifCanvas = document.CreateCanvas();

        // Motif 1: Blue rectangle
        var rectGeometry = document.Utils.CreateRectangle(new RectangleF(0, 0, 50, 50));
        var rectPath = motifCanvas.AddPath(rectGeometry);
        rectPath.Fill = document.CreateSolidColorBrush(Color.Blue);

        // Motif 2: Green ellipse
        var ellipseGeometry = document.Utils.CreateEllipse(new PointF(75, 25), 25, 15);
        var ellipsePath = motifCanvas.AddPath(ellipseGeometry);
        ellipsePath.Fill = document.CreateSolidColorBrush(Color.Green);

        // Motif 3: Red circle (ellipse with equal radii)
        var circleGeometry = document.Utils.CreateEllipse(new PointF(150, 25), 20, 20);
        var circlePath = motifCanvas.AddPath(circleGeometry);
        circlePath.Fill = document.CreateSolidColorBrush(Color.Red);

        // Create a visual brush from the motif canvas
        var sourceRect = new RectangleF(0, 0, 200, 50);
        var viewboxRect = new RectangleF(0, 0, 200, 50);
        var visualBrush = document.CreateVisualBrush(motifCanvas, sourceRect, viewboxRect);

        // Create a larger rectangle on the page and fill it with the visual brush
        var mainGeometry = document.Utils.CreateRectangle(new RectangleF(100, 100, 400, 400));
        var mainPath = document.CreatePath(mainGeometry);
        mainPath.Fill = visualBrush;

        // Add the main path to the document's active page
        document.Add(mainPath);

        // Save the XPS document
        string outputPath = "output.xps";
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
