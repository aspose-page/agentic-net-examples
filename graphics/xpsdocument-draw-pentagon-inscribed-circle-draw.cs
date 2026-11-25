// Title: XpsDocument
// Description: XpsDocument, draw a pentagon inscribed in a circle, draw a circumscribed hexagon with distinct strokes, and save nestedPolygons.xps.
// Category: Graphics
// Tags: aspose-page, dotnet, csharp, graphics, xps
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xps/working-with-gradient/
// Source: https://docs.aspose.com/page/net/ps/working-with-clips/
// Source: https://docs.aspose.com/page/net/xps/working-with-images/
// Verified: compiled and executed successfully (licensed)
using System;
using System.Drawing;
using Aspose.Page.XPS;
using Aspose.Page.XPS.XpsModel;

class Program
{
    static void Main()
    {
        using var document = new XpsDocument();

        // Ensure a page exists
        document.AddPage();

        var canvas = document.AddCanvas();

        // Center of the shapes
        float centerX = 300f;
        float centerY = 300f;
        // Radius of the inscribed circle
        float radius = 100f;

        // Pentagonal shape inscribed in the circle
        var pentagonGeometry = document.Utils.CreateRegularInscribedNGon(5, new PointF(centerX, centerY), radius);
        var pentagonPath = canvas.AddPath(pentagonGeometry);
        pentagonPath.Stroke = document.CreateSolidColorBrush(Color.Blue);
        pentagonPath.StrokeThickness = 2f;
        pentagonPath.Fill = document.CreateSolidColorBrush(Color.FromArgb(128, 200, 200, 255));

        // Hexagonal shape circumscribed around the same circle (larger radius)
        float hexRadius = radius / (float)Math.Cos(Math.PI / 6.0);
        var hexagonGeometry = document.Utils.CreateRegularCircumscribedNGon(6, new PointF(centerX, centerY), hexRadius);
        var hexagonPath = canvas.AddPath(hexagonGeometry);
        hexagonPath.Stroke = document.CreateSolidColorBrush(Color.Red);
        hexagonPath.StrokeThickness = 2f;
        hexagonPath.Fill = document.CreateSolidColorBrush(Color.FromArgb(128, 255, 200, 200));

        string outputPath = "nestedPolygons.xps";
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
