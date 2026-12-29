// Title: Create a circumscribed hexagon around a green circle
// Description: Build an XpsDocument, create a circumscribed hexagon around a green circle, apply a magenta stroke, and save hexagonAroundCircle.xps.
// Category: Graphics
// Tags: aspose-page, dotnet, csharp, graphics, xps
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-shapes/
// Source: https://docs.aspose.com/page/net/xps/working-with-gradient/
// Source: https://docs.aspose.com/page/net/ps/working-with-clips/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.Drawing;
using Aspose.Page.XPS;

class Program
{
    static void Main()
    {
        var document = new XpsDocument();

        // Define circle center and radius
        var center = new PointF(200f, 200f);
        float radius = 80f;

        // Create a green filled circle
        var circleGeometry = document.Utils.CreateCircle(center, radius);
        var circlePath = document.AddPath(circleGeometry);
        circlePath.Fill = document.CreateSolidColorBrush(Color.Green);

        // Create a magenta stroked hexagon circumscribed around the same circle
        var hexGeometry = document.Utils.CreateRegularCircumscribedNGon(6, center, radius);
        var hexPath = document.AddPath(hexGeometry);
        hexPath.Stroke = document.CreateSolidColorBrush(Color.Magenta);
        hexPath.StrokeThickness = 2f;

        // Save the XPS document
        string outputPath = "hexagonAroundCircle.xps";
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
