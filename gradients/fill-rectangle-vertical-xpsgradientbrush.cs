// Title: Fill a rectangle with a vertical XpsGradientBrush
// Description: Create an XpsDocument, fill a rectangle with a vertical XpsGradientBrush, and save the file.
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
        // Create a new XPS document with a default page
        var document = new XpsDocument();
        var page = document.AddPage();
        page.Width = 600;
        page.Height = 800;

        // Define rectangle bounds
        var rect = new RectangleF(100, 100, 200, 300);

        // Create a vertical linear gradient brush (top to bottom)
        var startPoint = new PointF(0, 0);
        var endPoint = new PointF(0, rect.Height);
        var gradientBrush = document.CreateLinearGradientBrush(startPoint, endPoint);

        // Create gradient stops (red at top, blue at bottom)
        var stopRed = document.CreateGradientStop(Color.Red, 0f);
        var stopBlue = document.CreateGradientStop(Color.Blue, 1f);
        gradientBrush.GradientStops = new List<XpsGradientStop> { stopRed, stopBlue };

        // Create rectangle geometry and path, then assign the gradient brush as its fill
        var rectGeometry = document.Utils.CreateRectangle(rect); // returns XpsPathGeometry
        var rectanglePath = document.CreatePath(rectGeometry);
        rectanglePath.Fill = gradientBrush;

        // Add the rectangle path to the document (active page)
        document.Add(rectanglePath);

        // Save the XPS document
        string outputPath = "vertical_gradient.xps";
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
