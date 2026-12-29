// Title: Instantiate XpsDocument
// Description: Instantiate XpsDocument, combine three XpsGradientStop objects via AddRange, assign to path, save.
// Category: Gradients
// Tags: aspose-page, dotnet, csharp, gradients
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xps/working-with-gradient/
// Source: https://docs.aspose.com/page/net/ps/working-with-gradient/
// Source: https://docs.aspose.com/page/net/merge/xps/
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
        // Create a new XPS document (contains a default page)
        var document = new XpsDocument();

        // Add a canvas to the active page
        var canvas = document.AddCanvas();

        // Create three gradient stops
        var stop1 = document.CreateGradientStop(Color.Red, 0f);
        var stop2 = document.CreateGradientStop(Color.Green, 0.5f);
        var stop3 = document.CreateGradientStop(Color.Blue, 1f);

        // Combine the gradient stops into a list using AddRange
        var stops = new List<XpsGradientStop>();
        stops.AddRange(new[] { stop1, stop2, stop3 });

        // Create a linear gradient brush using the combined stops
        var brush = document.CreateLinearGradientBrush(stops, new PointF(0, 0), new PointF(200, 0));

        // Create a rectangle geometry
        var rect = new RectangleF(0, 0, 200, 100);
        var geometry = document.Utils.CreateRectangle(rect);

        // Add a path with the rectangle geometry and assign the gradient brush as fill
        var path = canvas.AddPath(geometry);
        path.Fill = brush;

        // Save the XPS document
        string outputPath = "output.xps";
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
