// Title: Draw a pentagon inside a circle
// Description: Create XpsDocument, draw a pentagon inside a circle, then draw a circumscribed hexagon with strokes, and save layeredPolygons.xps.
// Category: Graphics
// Tags: aspose-page, dotnet, csharp, graphics, xps
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xps/working-with-images/
// Source: https://docs.aspose.com/page/net/xps/working-with-gradient/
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
        var document = new XpsDocument();
        document.AddPage();

        var center = new PointF(300f, 400f);
        float radius = 100f;

        // Circle
        var circleGeometry = document.Utils.CreateCircle(center, radius);
        var circlePath = document.AddPath(circleGeometry);
        circlePath.Fill = document.CreateSolidColorBrush(Color.LightBlue);

        // Inscribed pentagon
        var pentagonGeometry = document.Utils.CreateRegularInscribedNGon(5, center, radius);
        var pentagonPath = document.AddPath(pentagonGeometry);
        pentagonPath.Fill = document.CreateSolidColorBrush(Color.Yellow);

        // Circumscribed hexagon with stroke
        var hexagonGeometry = document.Utils.CreateRegularCircumscribedNGon(6, center, radius);
        var hexagonPath = document.AddPath(hexagonGeometry);
        hexagonPath.Stroke = document.CreateSolidColorBrush(Color.Red);
        hexagonPath.StrokeThickness = 2f;

        string outputPath = "layeredPolygons.xps";
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
