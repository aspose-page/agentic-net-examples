// Title: Combine five XpsGradientStop objects via AddRange
// Description: Generate an XpsDocument, combine five XpsGradientStop objects via AddRange, apply to rectangle, and save.
// Category: Gradients
// Tags: aspose-page, dotnet, csharp, gradients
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
        var document = new XpsDocument();

        // Create a list and combine five gradient stops using AddRange
        var gradientStops = new List<XpsGradientStop>();

        var firstStops = new[]
        {
            document.CreateGradientStop(Color.Red, 0f),
            document.CreateGradientStop(Color.Orange, 0.25f)
        };
        gradientStops.AddRange(firstStops);

        var remainingStops = new List<XpsGradientStop>
        {
            document.CreateGradientStop(Color.Yellow, 0.5f),
            document.CreateGradientStop(Color.Green, 0.75f),
            document.CreateGradientStop(Color.Blue, 1f)
        };
        gradientStops.AddRange(remainingStops);

        // Create a linear gradient brush using the combined stops
        var startPoint = new PointF(0, 0);
        var endPoint = new PointF(200, 0);
        var brush = document.CreateLinearGradientBrush(gradientStops, startPoint, endPoint);

        // Create a rectangle geometry and a path, then apply the brush as fill
        var rect = new RectangleF(0, 0, 200, 100);
        var geometry = document.Utils.CreateRectangle(rect);
        var path = document.CreatePath(geometry);
        path.Fill = brush;

        // Add the path to the document and save
        document.Add(path);
        string outputPath = "gradient_output.xps";
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
