// Title: Define a rectangle path at coordinates
// Description: Create an XpsDocument, define a rectangle path at coordinates, fill it with a green brush, and save rectangle.xps.
// Category: Graphics
// Tags: aspose-page, dotnet, csharp, graphics, xps, brush
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/net/ps/working-with-transparency/
// Source: https://docs.aspose.com/net/ps/working-with-shapes/
// Source: https://docs.aspose.com/net/ps/working-with-textures/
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
        document.AddPage(true);

        // Define rectangle geometry at (50,100) with width 200 and height 150
        RectangleF rect = new RectangleF(50, 100, 200, 150);
        XpsPathGeometry rectGeometry = document.Utils.CreateRectangle(rect);

        // Create a solid green brush
        XpsSolidColorBrush greenBrush = document.CreateSolidColorBrush(Color.Green);

        // Add a canvas to the active page and place the rectangle path on it
        var canvas = document.AddCanvas();
        XpsPath path = canvas.AddPath(rectGeometry);
        path.Fill = greenBrush;

        // Save the XPS document
        string outputPath = "rectangle.xps";
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
