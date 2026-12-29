// Title: Define green
// Description: Create an XpsDocument, define green and yellow gradient stops, add via AddRange, fill rectangle, save.
// Category: Gradients
// Tags: aspose-page, dotnet, csharp, gradients, gradient
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xps/working-with-gradient/
// Source: https://docs.aspose.com/page/net/ps/working-with-gradient/
// Source: https://docs.aspose.com/page/net/ps/working-with-transparency/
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
        // Create a new empty XPS document with a default page
        var document = new XpsDocument();

        // Create gradient stops: green at offset 0, yellow at offset 1
        var stops = new List<XpsGradientStop>();
        stops.AddRange(new[]
        {
            document.CreateGradientStop(Color.Green, 0f),
            document.CreateGradientStop(Color.Yellow, 1f)
        });

        // Create a horizontal linear gradient brush using the stops
        var brush = document.CreateLinearGradientBrush(stops, new PointF(0, 0), new PointF(200, 0));

        // Create a rectangle geometry (200x100) at (0,0)
        var rectGeometry = document.Utils.CreateRectangle(new RectangleF(0, 0, 200, 100));

        // Create a path from the rectangle geometry and assign the gradient brush as its fill
        var path = document.CreatePath(rectGeometry);
        path.Fill = brush;

        // Add the path to the document (active page)
        document.Add(path);

        // Save the XPS document
        string outputPath = "gradient.xps";
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
