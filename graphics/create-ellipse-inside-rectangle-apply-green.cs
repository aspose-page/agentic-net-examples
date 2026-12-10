// Title: Create an ellipse inside a rectangle
// Description: Build XpsDocument, create an ellipse inside a rectangle, apply green fill, and save ellipseInRect.xps.
// Category: Graphics
// Tags: aspose-page, dotnet, csharp, graphics, xps
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-shapes/
// Source: https://docs.aspose.com/page/net/xps/working-with-images/
// Source: https://docs.aspose.com/page/net/xps/working-with-gradient/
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
        var page = document.AddPage();

        // Add a canvas to the page
        var canvas = document.AddCanvas();

        // Define a rectangle
        var rect = new RectangleF(100, 100, 200, 150);
        var rectGeometry = document.Utils.CreateRectangle(rect);
        var rectPath = canvas.AddPath(rectGeometry);
        // Optional: set rectangle stroke
        rectPath.Stroke = document.CreateSolidColorBrush(Color.Black);
        rectPath.StrokeThickness = 1;

        // Define an ellipse inside the rectangle
        var center = new PointF(200, 175); // center of the rectangle
        var ellipseGeometry = document.Utils.CreateEllipse(center, 80, 50);
        var ellipsePath = canvas.AddPath(ellipseGeometry);
        // Apply green fill to the ellipse
        ellipsePath.Fill = document.CreateSolidColorBrush(Color.Green);

        // Save the XPS document
        string outputPath = "ellipseInRect.xps";
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
