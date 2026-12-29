// Title: Draw an ellipse with a magenta stroke
// Description: Create an XpsDocument, draw an ellipse with a magenta stroke and 75% opacity, and save ellipseOpacity.xps.
// Category: Graphics
// Tags: aspose-page, dotnet, csharp, graphics, xps
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-shapes/
// Source: https://docs.aspose.com/page/net/xps/working-with-transparency/
// Source: https://docs.aspose.com/page/net/xps/working-with-gradient/
// Verified: compiled and executed successfully (evaluation)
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

        // Add a canvas to the document
        var canvas = document.AddCanvas();

        // Create an ellipse geometry (center at (200,200), radiusX=100, radiusY=50)
        var ellipseGeometry = document.Utils.CreateEllipse(new PointF(200, 200), 100f, 50f);

        // Add the ellipse path to the canvas
        var ellipsePath = canvas.AddPath(ellipseGeometry);

        // Create a magenta brush with 75% opacity (alpha = 191)
        var magentaBrush = document.CreateSolidColorBrush(Color.FromArgb(191, 255, 0, 255));

        // Apply the brush as stroke and set stroke thickness
        ellipsePath.Stroke = magentaBrush;
        ellipsePath.StrokeThickness = 2f;

        // Save the XPS document
        string outputPath = "ellipseOpacity.xps";
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
