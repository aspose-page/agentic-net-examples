// Title: Create an ellipse centered at point
// Description: Generate an XpsDocument, create an ellipse centered at point, inscribe it in the defined rectangle, and save ellipse.xps.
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
        // Create a new empty XPS document with a default page
        var document = new XpsDocument();

        // Define the rectangle in which the ellipse will be inscribed
        RectangleF rect = new RectangleF(100, 100, 200, 150);
        // Calculate center and radii
        PointF center = new PointF(rect.X + rect.Width / 2f, rect.Y + rect.Height / 2f);
        float radiusX = rect.Width / 2f;
        float radiusY = rect.Height / 2f;

        // Create ellipse geometry
        var ellipseGeometry = document.Utils.CreateEllipse(center, radiusX, radiusY);

        // Create a canvas on the active page and add the ellipse path
        var canvas = document.AddCanvas();
        var ellipsePath = canvas.AddPath(ellipseGeometry);

        // Set fill brush (solid color)
        ellipsePath.Fill = document.CreateSolidColorBrush(Color.Red);

        // Save the XPS document
        string outputPath = "ellipse.xps";
        document.Save(outputPath);

        Console.WriteLine($"Saved {outputPath}");
    }
}
