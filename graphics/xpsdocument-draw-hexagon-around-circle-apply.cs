// Title: XpsDocument
// Description: XpsDocument, draw a hexagon around a circle, apply stroke, draw a segment inside the hexagon, and save hexagonWithSegment.xps.
// Category: Graphics
// Tags: aspose-page, dotnet, csharp, graphics, xps
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xps/working-with-gradient/
// Source: https://docs.aspose.com/page/net/ps/working-with-shapes/
// Source: https://docs.aspose.com/page/net/ps/working-with-clips/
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
        var page = document.AddPage();

        // Define common parameters
        var center = new PointF(300f, 300f);
        float radius = 100f;

        // Create and draw the circle
        var circleGeometry = document.Utils.CreateCircle(center, radius);
        var circlePath = document.AddPath(circleGeometry);
        circlePath.Stroke = document.CreateSolidColorBrush(Color.Blue);
        circlePath.StrokeThickness = 2f;

        // Create and draw the hexagon (regular 6‑gon) circumscribed around the circle
        var hexagonGeometry = document.Utils.CreateRegularCircumscribedNGon(6, center, radius);
        var hexagonPath = document.AddPath(hexagonGeometry);
        hexagonPath.Stroke = document.CreateSolidColorBrush(Color.Green);
        hexagonPath.StrokeThickness = 2f;

        // Create and draw a circular segment inside the hexagon
        // Use a smaller radius and a 60° sweep
        var segmentGeometry = document.Utils.CreateCircularSegment(center, radius * 0.5f, 0f, 60f);
        var segmentPath = document.AddPath(segmentGeometry);
        segmentPath.Stroke = document.CreateSolidColorBrush(Color.Red);
        segmentPath.StrokeThickness = 2f;

        // Save the XPS document
        string outputPath = "hexagonWithSegment.xps";
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
