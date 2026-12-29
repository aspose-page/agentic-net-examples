// Title: Paint a path with a visual brush sourced from a canvas containing background motif paths
// Description: Create an XPS document, paint a path with a visual brush sourced from a canvas containing background motif paths, and save XPS output.
// Category: Brushes
// Tags: aspose-page, dotnet, csharp, brushes, xps, brush
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/aspose-page-for-net-19-6-release-notes/
// Source: https://docs.aspose.com/page/net/feature-list/
// Source: https://docs.aspose.com/page/net/ps/working-with-textures/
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

        // Create a canvas that will hold the background motif paths
        XpsCanvas motifCanvas = document.AddCanvas();

        // Create a simple rectangle geometry for the motif
        XpsPathGeometry motifGeometry = document.Utils.CreateRectangle(new RectangleF(0, 0, 50, 50));

        // Add the rectangle path to the motif canvas and fill it with a solid color
        XpsPath motifPath = motifCanvas.AddPath(motifGeometry);
        motifPath.Fill = document.CreateSolidColorBrush(Color.LightBlue);

        // Create a visual brush that uses the motif canvas as its visual source
        XpsVisualBrush visualBrush = document.CreateVisualBrush(
            motifCanvas,
            new RectangleF(0, 0, 50, 50),   // source rectangle
            new RectangleF(0, 0, 50, 50));  // viewbox rectangle

        // Create a larger rectangle geometry that will be painted with the visual brush
        XpsPathGeometry mainGeometry = document.Utils.CreateRectangle(new RectangleF(0, 0, 200, 200));

        // Add the main path to the active page and set its fill to the visual brush
        XpsPath mainPath = document.AddPath(mainGeometry);
        mainPath.Fill = visualBrush;

        // Save the XPS document
        string outputPath = "output.xps";
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
