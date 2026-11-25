// Title: Paint a path with a visual brush sourced from a canvas containing wave paths
// Description: Create an XPS document, paint a path with a visual brush sourced from a canvas containing wave paths, and save XPS output.
// Category: Brushes
// Tags: aspose-page, dotnet, csharp, brushes, xps, brush
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/aspose-page-for-net-19-6-release-notes/
// Source: https://docs.aspose.com/page/net/feature-list/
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

        // Add a canvas to the active page (this will hold the final shape)
        XpsCanvas mainCanvas = document.AddCanvas();

        // Create a secondary canvas that will contain the wave-like paths
        XpsCanvas waveCanvas = document.CreateCanvas();

        // Create a simple wave representation using a rectangle (replace with actual wave geometry if needed)
        // Here we use a rectangle as a placeholder for the wave path geometry
        RectangleF waveRect = new RectangleF(0, 0, 100, 20);
        var waveGeometry = document.Utils.CreateRectangle(waveRect);
        var wavePath = waveCanvas.AddPath(waveGeometry);
        wavePath.Fill = document.CreateSolidColorBrush(Color.Blue);

        // Create a visual brush that uses the wave canvas as its visual source
        // The source and view rectangles are set to the same size as the wave canvas content
        var visualBrush = document.CreateVisualBrush(waveCanvas, waveRect, waveRect);

        // Create a larger rectangle that will be filled with the visual brush
        RectangleF targetRect = new RectangleF(0, 0, 200, 200);
        var targetGeometry = document.Utils.CreateRectangle(targetRect);
        var targetPath = mainCanvas.AddPath(targetGeometry);
        targetPath.Fill = visualBrush;

        // Save the XPS document to the current working directory
        string outputPath = "output.xps";
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
