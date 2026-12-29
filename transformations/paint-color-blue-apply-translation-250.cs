// Title: Set paint color to blue
// Description: Set paint color to blue, apply translation of 250 units right, fill rectangle defined with RectangleF, and save document.
// Category: Transformations
// Tags: aspose-page, dotnet, csharp, transformations
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-transformations/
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
        // Create a new XPS document
        var document = new XpsDocument();

        // Add a page to the document (default size)
        document.AddPage();

        // Create a solid blue brush
        var blueBrush = document.CreateSolidColorBrush(Color.Blue);

        // Create a rectangle geometry (e.g., 200x100)
        var rect = new RectangleF(0, 0, 200, 100);
        var geometry = document.Utils.CreateRectangle(rect);

        // Apply translation of 250 units to the right using a matrix created via the document
        var matrix = document.CreateMatrix(1, 0, 0, 1, 250, 0);
        geometry.Transform = matrix;

        // Add the path to the page using the geometry
        var path = document.AddPath(geometry);

        // Set the fill brush to blue
        path.Fill = blueBrush;

        // Save the document
        const string outputPath = "output.xps";
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
