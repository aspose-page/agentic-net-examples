// Title: Draw a green circle
// Description: Create XpsDocument, draw a green circle, then draw a pentagon inside it with red stroke, and save circlePentagon.xps.
// Category: Graphics
// Tags: aspose-page, dotnet, csharp, graphics, xps
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xps/working-with-images/
// Source: https://docs.aspose.com/page/net/xps/working-with-gradient/
// Source: https://docs.aspose.com/page/net/ps/working-with-clips/
// Verified: compiled and executed successfully (licensed)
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

        // Brushes
        var greenBrush = document.CreateSolidColorBrush(Color.Green);
        var redBrush = document.CreateSolidColorBrush(Color.Red);

        // Geometry parameters
        var center = new PointF(200f, 200f);
        float radius = 100f;

        // Create and add a green filled circle
        var circleGeometry = document.Utils.CreateCircle(center, radius);
        var circlePath = document.AddPath(circleGeometry);
        circlePath.Fill = greenBrush;

        // Create and add a pentagon (regular inscribed 5‑gon) with red stroke
        var pentagonGeometry = document.Utils.CreateRegularInscribedNGon(5, center, radius);
        var pentagonPath = document.AddPath(pentagonGeometry);
        pentagonPath.Stroke = redBrush;
        pentagonPath.StrokeThickness = 2f;

        // Save the XPS document
        string outputPath = "circlePentagon.xps";
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
