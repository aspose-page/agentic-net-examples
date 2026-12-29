// Title: XpsDocument
// Description: XpsDocument, draw a pentagon inscribed in a circle, draw a circumscribed hexagon with distinct strokes, and save nestedPolygons.xps.
// Category: Graphics
// Tags: aspose-page, dotnet, csharp, graphics, xps
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xps/working-with-gradient/
// Source: https://docs.aspose.com/page/net/ps/working-with-clips/
// Source: https://docs.aspose.com/page/net/xps/working-with-images/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.Drawing;
using Aspose.Page.XPS;

class Program
{
    static void Main()
    {
        var document = new XpsDocument();

        float centerX = 300f;
        float centerY = 300f;
        float radius = 100f;

        var pentagonGeometry = document.Utils.CreateRegularInscribedNGon(5, new PointF(centerX, centerY), radius);
        var pentagonPath = document.CreatePath(pentagonGeometry);
        pentagonPath.Stroke = document.CreateSolidColorBrush(Color.Red);
        pentagonPath.StrokeThickness = 2f;
        document.Add(pentagonPath);

        var hexagonGeometry = document.Utils.CreateRegularCircumscribedNGon(6, new PointF(centerX, centerY), radius);
        var hexagonPath = document.CreatePath(hexagonGeometry);
        hexagonPath.Stroke = document.CreateSolidColorBrush(Color.Blue);
        hexagonPath.StrokeThickness = 2f;
        document.Add(hexagonPath);

        string outputPath = "nestedPolygons.xps";
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
