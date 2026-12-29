// Title: Apply a vertical XpsGradientBrush to stacked rectangles
// Description: Create an XpsDocument, apply a vertical XpsGradientBrush to stacked rectangles, then save.
// Category: Gradients
// Tags: aspose-page, dotnet, csharp, gradients
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xps/working-with-gradient/
// Source: https://docs.aspose.com/page/net/ps/working-with-gradient/
// Source: https://docs.aspose.com/page/net/xps/working-with-images/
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
        string outputPath = "vertical_gradient.xps";

        var document = new XpsDocument();

        var gradientStops = new List<XpsGradientStop>
        {
            document.CreateGradientStop(Color.Red, 0f),
            document.CreateGradientStop(Color.Green, 0.5f),
            document.CreateGradientStop(Color.Blue, 1f)
        };

        XpsLinearGradientBrush gradientBrush = document.CreateLinearGradientBrush(
            gradientStops,
            new PointF(0f, 0f),
            new PointF(0f, 200f));

        float rectWidth = 200f;
        float rectHeight = 60f;
        float startX = 50f;
        for (int i = 0; i < 3; i++)
        {
            float startY = 20f + i * (rectHeight + 20f);
            XpsPathGeometry rectGeometry = document.Utils.CreateRectangle(new RectangleF(startX, startY, rectWidth, rectHeight));
            XpsPath rectPath = document.CreatePath(rectGeometry);
            rectPath.Fill = gradientBrush;
            document.Add(rectPath);
        }

        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
