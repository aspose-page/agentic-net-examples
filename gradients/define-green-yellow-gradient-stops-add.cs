// Title: Define green
// Description: Create an XpsDocument, define green and yellow gradient stops, add via AddRange, fill rectangle, save.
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
        string outputPath = "gradient.xps";
        try
        {
            var document = new XpsDocument();

            var canvas = document.AddCanvas();

            var rect = new RectangleF(0, 0, 200, 100);
            var rectGeometry = document.Utils.CreateRectangle(rect);

            var stopGreen = document.CreateGradientStop(Color.Green, 0f);
            var stopYellow = document.CreateGradientStop(Color.Yellow, 1f);
            var stops = new List<XpsGradientStop> { stopGreen, stopYellow };

            var startPoint = new PointF(0, 0);
            var endPoint = new PointF(200, 0);
            var linearBrush = document.CreateLinearGradientBrush(startPoint, endPoint);
            linearBrush.GradientStops = stops;

            var path = canvas.AddPath(rectGeometry);
            path.Fill = linearBrush;

            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            throw;
        }
    }
}
