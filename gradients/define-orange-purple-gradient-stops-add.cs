// Title: Define orange
// Description: Generate an XpsDocument, define orange and purple gradient stops, add via AddRange, fill ellipse, and save.
// Category: Gradients
// Tags: aspose-page, dotnet, csharp, gradients, gradient
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xps/working-with-gradient/
// Source: https://docs.aspose.com/page/net/ps/working-with-shapes/
// Source: https://docs.aspose.com/page/net/ps/working-with-gradient/
// Verified: compiled and executed successfully (licensed)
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

        // Add a canvas to the active page
        var canvas = document.AddCanvas();

        // Create an ellipse geometry (center at (100,100) with radii 100 and 75)
        var ellipse = document.Utils.CreateEllipse(new PointF(100f, 100f), 100f, 75f);

        // Create gradient stops
        var stopOrange = document.CreateGradientStop(Color.Orange, 0f);
        var stopPurple = document.CreateGradientStop(Color.Purple, 1f);
        var gradientStops = new List<XpsGradientStop> { stopOrange, stopPurple };

        // Create a linear gradient brush (horizontal)
        var gradientBrush = document.CreateLinearGradientBrush(gradientStops, new PointF(0f, 0f), new PointF(200f, 0f));

        // Create a path using the ellipse geometry and set its fill to the gradient brush
        var path = document.CreatePath(ellipse);
        path.Fill = gradientBrush;

        // Add the path to the canvas
        canvas.Add(path);

        // Save the XPS document
        string outputPath = "gradient_ellipse.xps";
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
