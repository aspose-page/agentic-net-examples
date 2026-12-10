// Title: Instantiate an XpsDocument
// Description: Instantiate an XpsDocument, combine gradient stops for teal and pink via AddRange, fill rectangle, and save.
// Category: Gradients
// Tags: aspose-page, dotnet, csharp, gradients, gradient
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xps/working-with-gradient/
// Source: https://docs.aspose.com/page/net/ps/working-with-gradient/
// Source: https://docs.aspose.com/page/net/ps/working-with-transparency/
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
        string outputPath = "output.xps";

        // Create a new XPS document with a default page
        XpsDocument document = new XpsDocument();
        XpsPage page = document.AddPage();
        page.Width = 600;
        page.Height = 400;

        // Define a rectangle geometry
        RectangleF rect = new RectangleF(100, 100, 400, 200);
        var rectangleGeometry = document.Utils.CreateRectangle(rect);

        // Create gradient stops for teal and pink
        var stopTeal = document.CreateGradientStop(Color.Teal, 0f);
        var stopPink = document.CreateGradientStop(Color.Pink, 1f);
        var stops = new List<XpsGradientStop> { stopTeal, stopPink };

        // Create a linear gradient brush and add the stops via AddRange
        var brush = document.CreateLinearGradientBrush(stops, new PointF(100, 100), new PointF(500, 100));

        // Fill the rectangle with the gradient brush
        var canvas = document.AddCanvas();
        var path = canvas.AddPath(rectangleGeometry);
        path.Fill = brush;

        // Save the XPS document
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
