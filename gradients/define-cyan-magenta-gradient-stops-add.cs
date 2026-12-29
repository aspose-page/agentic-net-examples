// Title: Define cyan
// Description: Generate an XpsDocument, define cyan and magenta gradient stops, add them, fill a polygon, and save.
// Category: Gradients
// Tags: aspose-page, dotnet, csharp, gradients, gradient
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xps/working-with-gradient/
// Source: https://docs.aspose.com/page/net/ps/working-with-gradient/
// Source: https://docs.aspose.com/page/net/ps/working-with-transparency/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.Collections.Generic;
using System.Drawing;
using Aspose.Page.XPS;
using Aspose.Page.XPS.XpsModel;

class Program
{
    static void Main()
    {
        // Create a new XPS document
        var document = new XpsDocument();

        // Create a rectangular geometry (used as a polygon example)
        var geometry = document.Utils.CreateRectangle(new RectangleF(100, 100, 100, 100));

        // Create a path from the geometry
        var path = document.CreatePath(geometry);

        // Create gradient stops: cyan at offset 0, magenta at offset 1
        var cyanStop = document.CreateGradientStop(Color.Cyan, 0f);
        var magentaStop = document.CreateGradientStop(Color.Magenta, 1f);
        var gradientStops = new List<XpsGradientStop> { cyanStop, magentaStop };

        // Create a linear gradient brush from left to right
        var brush = document.CreateLinearGradientBrush(gradientStops, new PointF(0, 0), new PointF(200, 0));

        // Apply the gradient brush as fill for the path
        path.Fill = brush;

        // Add the path to the document (active page)
        document.Add(path);

        // Save the XPS document
        string outputPath = "gradient_polygon.xps";
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
