// Title: Instantiate an XpsDocument
// Description: Instantiate an XpsDocument, assign a horizontal XpsGradientBrush to multiple XpsPath objects, then save.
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
        // Create a new XPS document
        var document = new XpsDocument();

        // Define two rectangles
        var rect1 = new RectangleF(0, 0, 200, 100);
        var rect2 = new RectangleF(0, 120, 200, 100);

        // Create geometries for the rectangles using the document utilities
        var geometry1 = document.Utils.CreateRectangle(rect1);
        var geometry2 = document.Utils.CreateRectangle(rect2);

        // Create gradient stops
        var stop1 = document.CreateGradientStop(Color.Red, 0f);
        var stop2 = document.CreateGradientStop(Color.Blue, 1f);
        var stops = new List<XpsGradientStop> { stop1, stop2 };

        // Create a horizontal linear gradient brush
        var brush = document.CreateLinearGradientBrush(stops, new PointF(0, 0), new PointF(200, 0));

        // Add the first path and assign the gradient brush
        var path1 = document.AddPath(geometry1);
        path1.Fill = brush;

        // Add the second path and assign the same gradient brush
        var path2 = document.AddPath(geometry2);
        path2.Fill = brush;

        // Save the XPS document
        string outputPath = "output.xps";
        document.Save(outputPath);

        Console.WriteLine($"Saved {outputPath}");
    }
}
