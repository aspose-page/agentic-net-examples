// Title: Draw a circumscribed hexagon around a circle
// Description: Build XpsDocument, draw a circumscribed hexagon around a circle, fill hexagon with green brush, and save hexagonFilled.xps.
// Category: Graphics
// Tags: aspose-page, dotnet, csharp, graphics, xps, brush
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xps/working-with-visual-brush/
// Source: https://docs.aspose.com/page/net/ps/working-with-textures/
// Source: https://docs.aspose.com/page/net/xps/working-with-gradient/
// Verified: compiled and executed successfully (licensed)
using System;
using System.Drawing;
using Aspose.Page.XPS;

class Program
{
    static void Main()
    {
        // Create a new XPS document with a default page
        var document = new XpsDocument();

        // Set page size
        var page = document.AddPage();
        page.Width = 500;
        page.Height = 500;

        // Add a canvas to the active page
        var canvas = document.AddCanvas();

        // Define circle center and radius
        var center = new PointF(250f, 250f);
        float radius = 100f;

        // Create geometries
        var circleGeometry = document.Utils.CreateCircle(center, radius);
        var hexagonGeometry = document.Utils.CreateRegularCircumscribedNGon(6, center, radius);

        // Add circle path (optional stroke)
        var circlePath = canvas.AddPath(circleGeometry);
        // You could set a stroke here if desired, e.g., circlePath.Stroke = document.CreateSolidColorBrush(Color.Black);

        // Add hexagon path and fill it with green
        var hexagonPath = canvas.AddPath(hexagonGeometry);
        var greenBrush = document.CreateSolidColorBrush(Color.Green);
        hexagonPath.Fill = greenBrush;

        // Save the XPS document
        string outputPath = "hexagonFilled.xps";
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
