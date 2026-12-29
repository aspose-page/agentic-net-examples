// Title: Draw a green circle with 80% opacity
// Description: Create XpsDocument, draw a green circle with 80% opacity, then draw a red stroked pentagon inside, and save transparentCirclePentagon.xps.
// Category: Graphics
// Tags: aspose-page, dotnet, csharp, graphics, xps
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xps/working-with-transparency/
// Source: https://docs.aspose.com/page/net/xps/working-with-images/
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

        // Create a canvas on the active page
        var canvas = document.AddCanvas();

        // Define circle center and radius
        var center = new PointF(200f, 200f);
        float radius = 100f;

        // Create circle geometry and path
        var circleGeometry = document.Utils.CreateCircle(center, radius);
        var circlePath = document.AddPath(circleGeometry);
        // Fill with green at 80% opacity
        var green = Color.FromArgb(204, 0, 255, 0);
        circlePath.Fill = document.CreateSolidColorBrush(green);
        canvas.Add(circlePath);

        // Create pentagon geometry inscribed in the same circle
        var pentagonGeometry = document.Utils.CreateRegularInscribedNGon(5, center, radius);
        var pentagonPath = document.AddPath(pentagonGeometry);
        // Stroke with red color
        pentagonPath.Stroke = document.CreateSolidColorBrush(Color.Red);
        pentagonPath.StrokeThickness = 2f;
        canvas.Add(pentagonPath);

        string outputPath = "transparentCirclePentagon.xps";
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
