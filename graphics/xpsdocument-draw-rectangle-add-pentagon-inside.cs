// Title: XpsDocument
// Description: XpsDocument, draw a rectangle, add a pentagon inside it with shape utilities, apply red stroke, and save rectPentagon.xps.
// Category: Graphics
// Tags: aspose-page, dotnet, csharp, graphics, xps, shape
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-shapes/
// Source: https://docs.aspose.com/page/net/ps/working-with-textures/
// Source: https://docs.aspose.com/page/net/xps/working-with-images/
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

        // Create rectangle geometry
        var rect = new RectangleF(100, 100, 300, 200);
        var rectGeom = document.Utils.CreateRectangle(rect);
        var rectPath = document.AddPath(rectGeom);
        rectPath.Stroke = document.CreateSolidColorBrush(Color.Red);
        rectPath.StrokeThickness = 2;

        // Create pentagon geometry (regular inscribed pentagon)
        var center = new PointF(250, 200);
        var radius = 80f;
        var pentGeom = document.Utils.CreateRegularInscribedNGon(5, center, radius);
        var pentPath = document.AddPath(pentGeom);
        pentPath.Stroke = document.CreateSolidColorBrush(Color.Red);
        pentPath.StrokeThickness = 2;

        string outputPath = "rectPentagon.xps";
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
