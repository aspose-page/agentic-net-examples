// Title: Draw a pentagon with red stroke
// Description: Create XpsDocument, draw a pentagon with red stroke, fill interior with green brush, and save filledPentagon.xps.
// Category: Graphics
// Tags: aspose-page, dotnet, csharp, graphics, xps, brush
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-textures/
// Source: https://docs.aspose.com/page/net/ps/working-with-gradient/
// Source: https://docs.aspose.com/page/net/ps/working-with-shapes/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.Drawing;
using Aspose.Page.XPS;
using Aspose.Page.XPS.XpsModel;

class Program
{
    static void Main()
    {
        string outputPath = "filledPentagon.xps";

        // Create a new XPS document with a default page
        var document = new XpsDocument();
        document.AddPage();

        // Create a regular inscribed pentagon geometry (5 sides) centered at (200,200) with radius 100
        XpsPathGeometry pentagon = document.Utils.CreateRegularInscribedNGon(5, new PointF(200, 200), 100);

        // Add the geometry as a path to the document
        XpsPath path = document.AddPath(pentagon);

        // Set fill (green) and stroke (red) brushes
        path.Fill = document.CreateSolidColorBrush(Color.Green);
        path.Stroke = document.CreateSolidColorBrush(Color.Red);
        path.StrokeThickness = 2f;

        // Save the XPS document
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
