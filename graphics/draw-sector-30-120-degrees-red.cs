// Title: Draw a sector from 30 to 120 degrees with a red stroke
// Description: Build an XpsDocument, draw a sector from 30 to 120 degrees with a red stroke, and save sector.xps.
// Category: Graphics
// Tags: aspose-page, dotnet, csharp, graphics, xps
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xps/working-with-gradient/
// Source: https://docs.aspose.com/page/net/ps/working-with-shapes/
// Source: https://docs.aspose.com/page/net/xps/working-with-text/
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

        // Define the sector (pie slice) geometry: center at (200,200), radius 100, from 30° to 120°
        XpsPathGeometry geometry = document.Utils.CreatePieSlice(new PointF(200, 200), 100f, 30f, 120f);

        // Add the geometry as a path to the document
        XpsPath path = document.AddPath(geometry);

        // Create a red solid color brush for the stroke
        var redBrush = document.CreateSolidColorBrush(Color.Red);

        // Apply the stroke brush and set thickness
        path.Stroke = redBrush;
        path.StrokeThickness = 2f;

        // Save the XPS document
        string outputPath = "sector.xps";
        document.Save(outputPath);

        Console.WriteLine($"Saved {outputPath}");
    }
}
