// Title: Apply translation of 250 units right
// Description: Apply translation of 250 units right, set current paint color to green, fill rectangle, then save document.
// Category: Transformations
// Tags: aspose-page, dotnet, csharp, transformations
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-transformations/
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
        // Create a new XPS document
        var document = new XpsDocument();

        // Add a page (default size)
        document.AddPage();

        // Add a canvas to the current page
        var canvas = document.AddCanvas();

        // Create rectangle geometry (100,100)-(200,200)
        var rectGeometry = document.Utils.CreateRectangle(new RectangleF(100, 100, 100, 100));

        // Add the path to the canvas
        var path = canvas.AddPath(rectGeometry);

        // Set fill color to green using a solid color brush
        var greenBrush = document.CreateSolidColorBrush(Color.Green);
        path.Fill = greenBrush;

        // Apply translation of 250 units to the right
        var matrix = document.CreateMatrix(1, 0, 0, 1, 250, 0);
        path.RenderTransform = matrix;

        // Save the XPS document
        string outputPath = "output.xps";
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
