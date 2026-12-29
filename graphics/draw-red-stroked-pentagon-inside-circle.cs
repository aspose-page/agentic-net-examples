// Title: Draw a red‑stroked pentagon inside a circle
// Description: Create XpsDocument, draw a red‑stroked pentagon inside a circle, add a circumscribed hexagon with magenta stroke, and save layeredShapes.xps.
// Category: Graphics
// Tags: aspose-page, dotnet, csharp, graphics, xps
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-shapes/
// Source: https://docs.aspose.com/page/net/xps/working-with-gradient/
// Source: https://docs.aspose.com/page/net/xps/working-with-images/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.Drawing;
using Aspose.Page.XPS;

class Program
{
    static void Main()
    {
        // Create a new empty XPS document
        var document = new XpsDocument();

        // Add a page and a canvas to the document
        document.AddPage(true);
        var canvas = document.AddCanvas();

        // Define circle center and radius
        var center = new PointF(200f, 200f);
        float radius = 100f;

        // Circle (optional visual reference)
        var circleGeom = document.Utils.CreateCircle(center, radius);
        var circlePath = canvas.AddPath(circleGeom);
        circlePath.Stroke = document.CreateSolidColorBrush(Color.Black);
        circlePath.StrokeThickness = 1f;

        // Red‑stroked pentagon inscribed in the circle
        var pentagonGeom = document.Utils.CreateRegularInscribedNGon(5, center, radius);
        var pentagonPath = canvas.AddPath(pentagonGeom);
        pentagonPath.Stroke = document.CreateSolidColorBrush(Color.Red);
        pentagonPath.StrokeThickness = 2f;

        // Magenta‑stroked hexagon circumscribed around the circle
        var hexagonGeom = document.Utils.CreateRegularCircumscribedNGon(6, center, radius);
        var hexagonPath = canvas.AddPath(hexagonGeom);
        hexagonPath.Stroke = document.CreateSolidColorBrush(Color.Magenta);
        hexagonPath.StrokeThickness = 2f;

        // Save the XPS document
        string outputPath = "layeredShapes.xps";
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
