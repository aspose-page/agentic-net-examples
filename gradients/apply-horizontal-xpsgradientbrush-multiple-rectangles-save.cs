// Title: Apply a horizontal XpsGradientBrush to multiple rectangles
// Description: Generate an XpsDocument, apply a horizontal XpsGradientBrush to multiple rectangles, then save.
// Category: Gradients
// Tags: aspose-page, dotnet, csharp, gradients
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xps/working-with-gradient/
// Source: https://docs.aspose.com/page/net/ps/working-with-gradient/
// Source: https://docs.aspose.com/page/net/xps/working-with-images/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.Drawing;
using System.Collections.Generic;
using Aspose.Page.XPS;
using Aspose.Page.XPS.XpsModel;

class Program
{
    static void Main()
    {
        var document = new XpsDocument();

        // Define gradient stops for a horizontal gradient (red to blue)
        var gradientStops = new List<XpsGradientStop>
        {
            document.CreateGradientStop(Color.Red, 0f),
            document.CreateGradientStop(Color.Blue, 1f)
        };

        // Create a horizontal linear gradient brush (left to right across 200 units)
        var startPoint = new PointF(0, 0);
        var endPoint = new PointF(200, 0);
        var gradientBrush = document.CreateLinearGradientBrush(gradientStops, startPoint, endPoint);

        // Helper method to create a rectangle path, apply the brush, and add it to the document
        void AddRectangle(RectangleF rect)
        {
            var geometry = document.Utils.CreateRectangle(rect);
            var path = document.CreatePath(geometry);
            path.Fill = gradientBrush;
            document.Add(path);
        }

        // Add multiple rectangles using the same gradient brush
        AddRectangle(new RectangleF(10, 10, 180, 80));
        AddRectangle(new RectangleF(10, 110, 180, 80));
        AddRectangle(new RectangleF(10, 210, 180, 80));

        // Save the XPS document
        string outputPath = "output.xps";
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
