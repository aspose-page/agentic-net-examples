// Title: Instantiate an XpsDocument
// Description: Instantiate an XpsDocument, apply a vertical XpsGradientBrush to a large rectangle, then save.
// Category: Gradients
// Tags: aspose-page, dotnet, csharp, gradients
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xps/working-with-gradient/
// Source: https://docs.aspose.com/page/net/ps/working-with-gradient/
// Source: https://docs.aspose.com/page/net/ps/working-with-transparency/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.Drawing;
using Aspose.Page.XPS;
using Aspose.Page.XPS.XpsModel;

class Program
{
    static void Main()
    {
        string outputPath = "output.xps";

        // Create an empty XPS document with a default page
        XpsDocument document = new XpsDocument();

        // Define rectangle size
        float rectWidth = 600f;
        float rectHeight = 800f;
        RectangleF rect = new RectangleF(0, 0, rectWidth, rectHeight);

        // Create rectangle geometry using the utility method
        XpsPathGeometry rectGeometry = document.Utils.CreateRectangle(rect);

        // Create a path from the geometry
        XpsPath rectanglePath = document.CreatePath(rectGeometry);

        // Create a vertical linear gradient brush (top to bottom)
        XpsLinearGradientBrush gradientBrush = document.CreateLinearGradientBrush(
            new PointF(0, 0),               // start point (top)
            new PointF(0, rectHeight));    // end point (bottom)

        // Add gradient stops
        gradientBrush.GradientStops.Add(document.CreateGradientStop(Color.Red, 0f));
        gradientBrush.GradientStops.Add(document.CreateGradientStop(Color.Blue, 1f));

        // Apply the gradient brush to the rectangle's fill
        rectanglePath.Fill = gradientBrush;

        // Add the rectangle to the document
        document.Add(rectanglePath);

        // Save the XPS document
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
