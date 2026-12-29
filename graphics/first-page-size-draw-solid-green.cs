// Title: Set the first page size
// Description: Create a new XpsDocument, set the first page size, draw a solid green circle, and save output.xps.
// Category: Graphics
// Tags: aspose-page, dotnet, csharp, graphics, xps, page
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/net/xps/working-with-images/
// Source: https://docs.aspose.com/net/ps/working-with-pages/
// Source: https://docs.aspose.com/net/xps/working-with-gradient/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.Drawing;
using Aspose.Page.XPS;

class Program
{
    static void Main()
    {
        var document = new XpsDocument();

        // Set the first page size
        var page = document.Page;
        page.Width = 600;
        page.Height = 600;

        // Create a green circle geometry
        var circleGeometry = document.Utils.CreateCircle(new PointF(300f, 300f), 100f);

        // Add a canvas and the circle path with solid green fill
        var canvas = document.AddCanvas();
        var path = canvas.AddPath(circleGeometry);
        path.Fill = document.CreateSolidColorBrush(Color.Green);

        // Save the XPS document
        string outputPath = "output.xps";
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
