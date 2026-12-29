// Title: Create an ellipse inside a rectangle
// Description: Build XpsDocument, create an ellipse inside a rectangle, apply green fill, and save ellipseInRect.xps.
// Category: Graphics
// Tags: aspose-page, dotnet, csharp, graphics, xps
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-shapes/
// Source: https://docs.aspose.com/page/net/xps/working-with-images/
// Source: https://docs.aspose.com/page/net/xps/working-with-gradient/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.Drawing;
using Aspose.Page.XPS;

class Program
{
    static void Main()
    {
        // Create a new XPS document
        var document = new XpsDocument();

        // Add a page and make it active
        document.AddPage(true);

        // Define a rectangle geometry
        RectangleF rect = new RectangleF(100, 100, 300, 200);
        var rectGeometry = document.Utils.CreateRectangle(rect);

        // Define an ellipse geometry that fits inside the rectangle
        PointF center = new PointF(250, 200); // center of the rectangle
        var ellipseGeometry = document.Utils.CreateEllipse(center, 100, 50); // radiusX, radiusY

        // Create a solid green brush
        var greenBrush = document.CreateSolidColorBrush(Color.Green);

        // Create and add rectangle path
        var rectPath = document.AddPath(rectGeometry);
        rectPath.Fill = greenBrush;

        // Create and add ellipse path
        var ellipsePath = document.AddPath(ellipseGeometry);
        ellipsePath.Fill = greenBrush;

        // Save the XPS document
        string outputPath = "ellipseInRect.xps";
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
