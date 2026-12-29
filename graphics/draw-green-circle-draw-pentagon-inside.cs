// Title: Draw a green circle
// Description: Create XpsDocument, draw a green circle, then draw a pentagon inside it with red stroke, and save circlePentagon.xps.
// Category: Graphics
// Tags: aspose-page, dotnet, csharp, graphics, xps
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xps/working-with-images/
// Source: https://docs.aspose.com/page/net/xps/working-with-gradient/
// Source: https://docs.aspose.com/page/net/ps/working-with-clips/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.Drawing;
using Aspose.Page.XPS;

class Program
{
    static void Main()
    {
        // Create a new XPS document with a default page
        var document = new XpsDocument();

        // Define circle parameters
        var center = new PointF(200f, 200f);
        float radius = 100f;

        // Create green solid brush
        var greenBrush = document.CreateSolidColorBrush(Color.Green);

        // Create circle geometry and path
        var circleGeometry = document.Utils.CreateCircle(center, radius);
        var circlePath = document.CreatePath(circleGeometry);
        circlePath.Fill = greenBrush;

        // Add circle to the document
        document.Add(circlePath);

        // Create red solid brush for pentagon stroke
        var redBrush = document.CreateSolidColorBrush(Color.Red);

        // Create pentagon geometry (inscribed in the same circle)
        var pentagonGeometry = document.Utils.CreateRegularInscribedNGon(5, center, radius);
        var pentagonPath = document.CreatePath(pentagonGeometry);
        pentagonPath.Stroke = redBrush;
        pentagonPath.StrokeThickness = 2f;

        // Add pentagon to the document
        document.Add(pentagonPath);

        // Save the XPS document
        string outputPath = "circlePentagon.xps";
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
