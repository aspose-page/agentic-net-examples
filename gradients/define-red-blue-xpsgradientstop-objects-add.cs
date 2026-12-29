// Title: Define red
// Description: Create a new XpsDocument, define red and blue XpsGradientStop objects, add them, and save.
// Category: Gradients
// Tags: aspose-page, dotnet, csharp, gradients
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xps/working-with-gradient/
// Source: https://docs.aspose.com/page/net/xps/working-with-images/
// Source: https://docs.aspose.com/page/net/xps/working-with-text/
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
        // Create a new empty XPS document
        var document = new XpsDocument();

        // Add a page and a canvas to the document
        document.AddPage();
        var canvas = document.AddCanvas();

        // Create gradient stops: red at offset 0, blue at offset 1
        var redStop = document.CreateGradientStop(Color.Red, 0f);
        var blueStop = document.CreateGradientStop(Color.Blue, 1f);
        var stops = new List<XpsGradientStop> { redStop, blueStop };

        // Create a horizontal linear gradient brush using the stops
        var brush = document.CreateLinearGradientBrush(stops, new PointF(0, 0), new PointF(200, 0));

        // Create a rectangle geometry
        var rectGeometry = document.Utils.CreateRectangle(new RectangleF(0, 0, 200, 100));

        // Add the rectangle as a path to the canvas and apply the gradient brush as fill
        var path = canvas.AddPath(rectGeometry);
        path.Fill = brush;

        // Save the XPS document
        string outputPath = "gradient.xps";
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
