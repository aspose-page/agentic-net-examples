// Title: Instantiate an XpsDocument
// Description: Instantiate an XpsDocument, combine gradient stops for teal and pink via AddRange, fill rectangle, and save.
// Category: Gradients
// Tags: aspose-page, dotnet, csharp, gradients, gradient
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
        // Create a new empty XPS document
        XpsDocument document = new XpsDocument();

        // Add a page to the document and make it active
        document.AddPage(true);

        // Define a rectangle geometry
        XpsPathGeometry rectGeometry = document.Utils.CreateRectangle(new RectangleF(50, 50, 200, 100));

        // Create a path from the geometry
        XpsPath rectangle = document.CreatePath(rectGeometry);

        // Create gradient stops for teal and pink
        XpsGradientStop tealStop = document.CreateGradientStop(Color.FromArgb(0, 128, 128), 0f);
        XpsGradientStop pinkStop = document.CreateGradientStop(Color.FromArgb(255, 192, 203), 1f);

        // Combine the stops using AddRange
        List<XpsGradientStop> stops = new List<XpsGradientStop>();
        stops.AddRange(new[] { tealStop, pinkStop });

        // Create a linear gradient brush using the combined stops
        XpsLinearGradientBrush brush = document.CreateLinearGradientBrush(
            stops,
            new PointF(50, 50),          // start point
            new PointF(250, 150)         // end point
        );

        // Apply the brush to fill the rectangle
        rectangle.Fill = brush;

        // Add the rectangle to the document
        document.Add(rectangle);

        // Save the XPS document
        string outputPath = "gradient_output.xps";
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
