// Title: Draw a pentagon inscribed in a green circle
// Description: Generate an XpsDocument, draw a pentagon inscribed in a green circle, apply a red stroke, and save pentagonInCircle.xps.
// Category: Graphics
// Tags: aspose-page, dotnet, csharp, graphics, xps
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xps/working-with-gradient/
// Source: https://docs.aspose.com/page/net/ps/working-with-shapes/
// Source: https://docs.aspose.com/page/net/ps/working-with-textures/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.Drawing;
using Aspose.Page.XPS;
using Aspose.Page.XPS.XpsModel;

class Program
{
    static void Main()
    {
        // Create a new XPS document with a default page
        var document = new XpsDocument();

        // Define colors
        var greenBrush = document.CreateSolidColorBrush(Color.Green);
        var redBrush = document.CreateSolidColorBrush(Color.Red);

        // Center and radius for the circle and pentagon
        var center = new PointF(200f, 200f);
        float radius = 100f;

        // Create a green circle
        var circleGeometry = document.Utils.CreateCircle(center, radius);
        var circlePath = document.CreatePath(circleGeometry);
        circlePath.Fill = greenBrush;
        document.Add(circlePath);

        // Create a pentagon inscribed in the same circle
        var pentagonGeometry = document.Utils.CreateRegularInscribedNGon(5, center, radius);
        var pentagonPath = document.CreatePath(pentagonGeometry);
        pentagonPath.Stroke = redBrush;
        pentagonPath.StrokeThickness = 2f;
        document.Add(pentagonPath);

        // Save the XPS document
        string outputPath = "pentagonInCircle.xps";
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
