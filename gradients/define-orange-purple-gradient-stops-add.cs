// Title: Define orange
// Description: Generate an XpsDocument, define orange and purple gradient stops, add via AddRange, fill ellipse, and save.
// Category: Gradients
// Tags: aspose-page, dotnet, csharp, gradients, gradient
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xps/working-with-gradient/
// Source: https://docs.aspose.com/page/net/ps/working-with-shapes/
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
        var document = new XpsDocument();

        var orangeStop = document.CreateGradientStop(Color.Orange, 0.0f);
        var purpleStop = document.CreateGradientStop(Color.Purple, 1.0f);
        var stops = new List<XpsGradientStop>();
        stops.AddRange(new[] { orangeStop, purpleStop });

        var startPoint = new PointF(0, 0);
        var endPoint = new PointF(200, 0);
        var linearBrush = document.CreateLinearGradientBrush(stops, startPoint, endPoint);

        var ellipseGeometry = document.Utils.CreateEllipse(new PointF(150, 150), 80, 50);
        var ellipsePath = document.CreatePath(ellipseGeometry);
        ellipsePath.Fill = linearBrush;

        var canvas = document.AddCanvas();
        canvas.Add(ellipsePath);

        string outputPath = "gradient_ellipse.xps";
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
