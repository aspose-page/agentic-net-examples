// Title: Combine a green circle
// Description: Create XpsDocument, combine a green circle and a red‑stroked pentagon on the same page, and save composite.xps.
// Category: Graphics
// Tags: aspose-page, dotnet, csharp, graphics, xps, page
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xps/working-with-images/
// Source: https://docs.aspose.com/page/net/xps/working-with-gradient/
// Source: https://docs.aspose.com/page/net/merge/xps/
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

        // Create brushes
        var greenBrush = document.CreateSolidColorBrush(Color.Green);
        var redBrush = document.CreateSolidColorBrush(Color.Red);

        // Create geometries
        var circleGeometry = document.Utils.CreateCircle(new PointF(200f, 200f), 100f);
        var pentagonGeometry = document.Utils.CreateRegularInscribedNGon(5, new PointF(200f, 200f), 80f);

        // Add circle path and set fill
        var circlePath = document.AddPath(circleGeometry);
        circlePath.Fill = greenBrush;

        // Add pentagon path and set stroke
        var pentagonPath = document.AddPath(pentagonGeometry);
        pentagonPath.Stroke = redBrush;
        pentagonPath.StrokeThickness = 2f;

        // Save the document
        string outputPath = "composite.xps";
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
