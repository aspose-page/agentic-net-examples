// Title: Instantiate an XpsDocument
// Description: Instantiate an XpsDocument, define four XpsGradientStop objects, add via AddRange, fill a circle, and save.
// Category: Gradients
// Tags: aspose-page, dotnet, csharp, gradients
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xps/working-with-gradient/
// Source: https://docs.aspose.com/page/net/ps/working-with-gradient/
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
        // Create a new XPS document with a default page
        var document = new XpsDocument();

        // Define four gradient stops
        var gradientStops = new List<XpsGradientStop>();
        gradientStops.AddRange(new[]
        {
            document.CreateGradientStop(Color.Red, 0f),
            document.CreateGradientStop(Color.Green, 0.33f),
            document.CreateGradientStop(Color.Blue, 0.66f),
            document.CreateGradientStop(Color.Yellow, 1f)
        });

        // Create a linear gradient brush using the stops
        var brush = document.CreateLinearGradientBrush(
            gradientStops,
            new PointF(0, 0),          // start point
            new PointF(200, 0)         // end point
        );

        // Create a circle geometry (center at (100,100), radius 80)
        var circleGeometry = document.Utils.CreateCircle(new PointF(100, 100), 80);

        // Create a path from the geometry and assign the gradient brush as fill
        var path = document.CreatePath(circleGeometry);
        path.Fill = brush;

        // Add the path to the document
        document.Add(path);

        // Save the XPS document
        string outputPath = "gradient_circle.xps";
        document.Save(outputPath);

        // Confirmation output
        Console.WriteLine($"Saved {outputPath}");
    }
}
