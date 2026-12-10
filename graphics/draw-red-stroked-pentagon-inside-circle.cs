// Title: Draw a red‑stroked pentagon inside a circle
// Description: Create XpsDocument, draw a red‑stroked pentagon inside a circle, add a circumscribed hexagon with magenta stroke, and save layeredShapes.xps.
// Category: Graphics
// Tags: aspose-page, dotnet, csharp, graphics, xps
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-shapes/
// Source: https://docs.aspose.com/page/net/xps/working-with-gradient/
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
        // Create a new XPS document (default page is created)
        var document = new XpsDocument();

        // Add a canvas to the active page
        XpsCanvas canvas = document.AddCanvas();

        // Define center and radius for the circle
        PointF center = new PointF(200f, 200f);
        float radius = 100f;

        // Create geometries
        XpsPathGeometry circleGeom = document.Utils.CreateCircle(center, radius);
        XpsPathGeometry pentagonGeom = document.Utils.CreateRegularInscribedNGon(5, center, radius);
        XpsPathGeometry hexagonGeom = document.Utils.CreateRegularCircumscribedNGon(6, center, radius);

        // Create brushes
        var redBrush = document.CreateSolidColorBrush(Color.Red);
        var magentaBrush = document.CreateSolidColorBrush(Color.Magenta);

        // Add circle (optional visual, no stroke)
        XpsPath circlePath = canvas.AddPath(circleGeom);
        // No stroke for the circle; you could set a thin stroke if desired
        // circlePath.Stroke = redBrush;
        // circlePath.StrokeThickness = 1;

        // Add red‑stroked pentagon
        XpsPath pentagonPath = canvas.AddPath(pentagonGeom);
        pentagonPath.Stroke = redBrush;
        pentagonPath.StrokeThickness = 2;

        // Add magenta‑stroked hexagon
        XpsPath hexagonPath = canvas.AddPath(hexagonGeom);
        hexagonPath.Stroke = magentaBrush;
        hexagonPath.StrokeThickness = 2;

        // Save the XPS document
        string outputPath = "layeredShapes.xps";
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
