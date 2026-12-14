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

        // Build a canvas that will serve as the visual content for the brush
        XpsCanvas motifCanvas = document.CreateCanvas();

        // Add a star shape to the canvas
        var starPath = motifCanvas.AddPath(document.CreatePathGeometry(
            "M 25,0 L 31,18 L 50,18 L 35,29 L 41,47 L 25,36 L 9,47 L 15,29 L 0,18 L 19,18 Z"));
        starPath.Fill = document.CreateSolidColorBrush(Color.Gold);

        // Add a second star shifted to the right
        var starPath2 = motifCanvas.AddPath(document.CreatePathGeometry(
            "M 75,0 L 81,18 L 100,18 L 85,29 L 91,47 L 75,36 L 59,47 L 65,29 L 50,18 L 69,18 Z"));
        starPath2.Fill = document.CreateSolidColorBrush(Color.Gold);

        // Create a visual brush from the canvas, set it to tile
        XpsVisualBrush visualBrush = document.CreateVisualBrush(
            motifCanvas,
            new RectangleF(0, 0, 100, 100),   // viewbox
            new RectangleF(0, 0, 100, 100));  // viewport
        visualBrush.TileMode = XpsTileMode.Tile;

        // Create two pages and fill each with a rectangle painted by the visual brush
        for (int i = 0; i < 2; i++)
        {
            // Add and activate a new page
            document.AddPage(true);

            // Add a rectangle covering the page area
            var rectPath = document.AddPath(document.CreatePathGeometry(
                "M 0,0 L 600,0 L 600,800 L 0,800 Z"));
            rectPath.Fill = visualBrush;
        }

        // Save the XPS document
        string outputPath = "output.xps";
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
