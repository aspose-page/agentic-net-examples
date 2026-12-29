// Title: Paint a path with a visual brush sourced from a canvas containing custom-background paths
// Description: Create an XPS document, paint a path with a visual brush sourced from a canvas containing custom-background paths, and save XPS output.
// Category: Brushes
// Tags: aspose-page, dotnet, csharp, brushes, xps, brush
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/aspose-page-for-net-19-6-release-notes/
// Source: https://docs.aspose.com/page/net/feature-list/
// Source: https://docs.aspose.com/page/net/xps/working-with-visual-brush/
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

        // Create a canvas that will serve as the visual source
        var backgroundCanvas = document.CreateCanvas();

        // Add a rectangle to the background canvas
        var bgRectGeometry = document.Utils.CreateRectangle(new RectangleF(0, 0, 200, 200));
        var bgPath = backgroundCanvas.AddPath(bgRectGeometry);
        var bgBrush = document.CreateSolidColorBrush(Color.LightGray);
        bgPath.Fill = bgBrush;

        // Create a visual brush from the background canvas
        var sourceRect = new RectangleF(0, 0, 200, 200);
        var viewboxRect = new RectangleF(0, 0, 200, 200);
        var visualBrush = document.CreateVisualBrush(backgroundCanvas, sourceRect, viewboxRect);

        // Add a larger rectangle to the page and fill it with the visual brush
        var mainRectGeometry = document.Utils.CreateRectangle(new RectangleF(50, 50, 300, 300));
        var mainPath = document.AddPath(mainRectGeometry);
        mainPath.Fill = visualBrush;

        // Save the XPS document
        string outputPath = "output.xps";
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
