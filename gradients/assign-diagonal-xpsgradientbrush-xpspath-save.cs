// Title: Assign a diagonal XpsGradientBrush to an XpsPath
// Description: Generate an XpsDocument, assign a diagonal XpsGradientBrush to an XpsPath, and save.
// Category: Gradients
// Tags: aspose-page, dotnet, csharp, gradients
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xps/working-with-gradient/
// Source: https://docs.aspose.com/page/net/xps/working-with-images/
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

        // Create a rectangle geometry (200x200) on the active page
        var rectGeometry = document.Utils.CreateRectangle(new RectangleF(0, 0, 200, 200));

        // Create a path from the rectangle geometry
        var rectanglePath = document.CreatePath(rectGeometry);

        // Define gradient stops (red at start, blue at end)
        var stop1 = document.CreateGradientStop(Color.Red, 0f);
        var stop2 = document.CreateGradientStop(Color.Blue, 1f);
        var stops = new List<XpsGradientStop> { stop1, stop2 };

        // Create a diagonal linear gradient brush from top‑left to bottom‑right
        var gradientBrush = document.CreateLinearGradientBrush(stops, new PointF(0, 0), new PointF(200, 200));

        // Apply the gradient brush as the fill of the rectangle
        rectanglePath.Fill = gradientBrush;

        // Save the XPS document
        string outputPath = "output.xps";
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
