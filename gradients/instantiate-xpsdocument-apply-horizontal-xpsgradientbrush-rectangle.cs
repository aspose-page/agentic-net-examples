// Title: Instantiate an XpsDocument
// Description: Instantiate an XpsDocument, apply a horizontal XpsGradientBrush to a rectangle, then save.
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
        // Create a new XPS document
        XpsDocument document = new XpsDocument();

        // Add a page (optional, a default page is created automatically)
        XpsPage page = document.AddPage();

        // Define rectangle bounds
        RectangleF rect = new RectangleF(100, 100, 200, 100);

        // Create rectangle geometry and then a path from it
        XpsPathGeometry rectGeometry = document.Utils.CreateRectangle(rect);
        XpsPath rectanglePath = document.CreatePath(rectGeometry);

        // Create colors for gradient stops
        XpsColor redColor = document.CreateColor(Color.Red);
        XpsColor blueColor = document.CreateColor(Color.Blue);

        // Create gradient stops using the document factory methods
        XpsGradientStop stop1 = document.CreateGradientStop(redColor, 0f);
        XpsGradientStop stop2 = document.CreateGradientStop(blueColor, 1f);
        List<XpsGradientStop> stops = new List<XpsGradientStop> { stop1, stop2 };

        // Create a horizontal linear gradient brush (left to right of the rectangle)
        PointF startPoint = new PointF(rect.Left, rect.Top);
        PointF endPoint = new PointF(rect.Right, rect.Top);
        XpsLinearGradientBrush gradientBrush = document.CreateLinearGradientBrush(stops, startPoint, endPoint);

        // Apply the gradient brush to the rectangle
        rectanglePath.Fill = gradientBrush;

        // Add the rectangle to the document (adds to the active page)
        document.Add(rectanglePath);

        // Save the XPS document
        string outputPath = "output.xps";
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
