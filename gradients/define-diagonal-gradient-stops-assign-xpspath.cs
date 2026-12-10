// Title: Define diagonal gradient stops
// Description: Create an XpsDocument, define diagonal gradient stops, assign to XpsPath, fill a star shape, and save.
// Category: Gradients
// Tags: aspose-page, dotnet, csharp, gradients, gradient, shape
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xps/working-with-gradient/
// Source: https://docs.aspose.com/page/net/ps/working-with-gradient/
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
        // Create a new XPS document with a default page
        var document = new XpsDocument();
        var page = document.AddPage();

        // Define diagonal gradient stops using the factory method
        var gradientStops = new List<XpsGradientStop>
        {
            document.CreateGradientStop(Color.Red, 0f),
            document.CreateGradientStop(Color.Yellow, 0.5f),
            document.CreateGradientStop(Color.Blue, 1f)
        };

        // Create a linear gradient brush (method provided by the API)
        var gradientBrush = document.CreateLinearGradientBrush(
            gradientStops,
            new PointF(0, 0),
            new PointF(200, 200));

        // Define the star shape using path markup syntax
        string starPathData = "M 100,0 L 124,70 L 196,70 L 138,114 L 160,184 L 100,144 L 40,184 L 62,114 L 4,70 L 76,70 Z";

        // Create the geometry from the markup string
        var geometry = document.CreatePathGeometry(starPathData);

        // Add the path to the page and set its fill to the gradient
        var path = document.AddPath(geometry);
        path.Fill = gradientBrush;

        // Save the XPS document
        string outputPath = "star_gradient.xps";
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
