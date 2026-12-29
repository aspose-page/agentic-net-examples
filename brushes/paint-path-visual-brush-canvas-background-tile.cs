// Title: Paint a path with a visual brush sourced from a canvas containing background tile paths
// Description: Create an XPS document, paint a path with a visual brush sourced from a canvas containing background tile paths, and save XPS output.
// Category: Brushes
// Tags: aspose-page, dotnet, csharp, brushes, xps, brush
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-textures/
// Source: https://docs.aspose.com/page/net/aspose-page-for-net-19-6-release-notes/
// Source: https://docs.aspose.com/page/net/feature-list/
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

        // Get the active page
        XpsPage page = document.Page;

        // -------------------------------------------------
        // Create a canvas that will serve as the visual source
        // -------------------------------------------------
        XpsCanvas tileCanvas = document.CreateCanvas();

        // Define a small rectangle geometry to be tiled
        RectangleF tileRect = new RectangleF(0, 0, 20, 20);
        var tileGeometry = document.Utils.CreateRectangle(tileRect);

        // Add the rectangle path to the canvas
        XpsPath tilePath = tileCanvas.AddPath(tileGeometry);
        // Fill the tile with a light gray solid color
        tilePath.Fill = document.CreateSolidColorBrush(Color.LightGray);
        // Optionally give the tile a thin border
        tilePath.Stroke = document.CreateSolidColorBrush(Color.DarkGray);
        tilePath.StrokeThickness = 0.5f;

        // -------------------------------------------------
        // Create a visual brush that uses the canvas as its visual
        // -------------------------------------------------
        // Source rectangle (area of the visual to use)
        RectangleF sourceRect = new RectangleF(0, 0, 20, 20);
        // Destination rectangle (how the brush maps onto the filled shape)
        RectangleF destRect = new RectangleF(0, 0, 20, 20);
        XpsVisualBrush visualBrush = document.CreateVisualBrush(tileCanvas, sourceRect, destRect);
        // Set the brush to tile the visual
        visualBrush.SetVisual(tileCanvas);

        // -------------------------------------------------
        // Create a larger rectangle that will be filled with the visual brush
        // -------------------------------------------------
        RectangleF mainRect = new RectangleF(50, 50, 300, 150);
        var mainGeometry = document.Utils.CreateRectangle(mainRect);
        XpsPath mainPath = document.AddPath(mainGeometry);
        mainPath.Fill = visualBrush;
        // Optional stroke for the main rectangle
        mainPath.Stroke = document.CreateSolidColorBrush(Color.Black);
        mainPath.StrokeThickness = 1.0f;

        // -------------------------------------------------
        // Save the XPS document
        // -------------------------------------------------
        string outputPath = "output.xps";
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
