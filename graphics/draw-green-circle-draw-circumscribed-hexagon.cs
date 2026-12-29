// Title: Draw a green circle
// Description: Build XpsDocument, draw a green circle, then draw a circumscribed hexagon with magenta stroke, and save circleHexagonComposite.xps.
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

        // Define circle parameters
        PointF center = new PointF(200f, 200f);
        float radius = 100f;

        // Create and style the green circle
        var circleGeometry = document.Utils.CreateCircle(center, radius);
        var circlePath = document.AddPath(circleGeometry);
        circlePath.Fill = document.CreateSolidColorBrush(Color.Green);

        // Create and style the circumscribed hexagon with magenta stroke
        var hexGeometry = document.Utils.CreateRegularCircumscribedNGon(6, center, radius);
        var hexPath = document.AddPath(hexGeometry);
        hexPath.Stroke = document.CreateSolidColorBrush(Color.Magenta);
        hexPath.StrokeThickness = 2f;

        // Save the XPS document
        string outputPath = "circleHexagonComposite.xps";
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
