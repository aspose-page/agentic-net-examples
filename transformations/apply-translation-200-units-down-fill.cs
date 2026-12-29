// Title: Apply translation of 200 units down
// Description: Apply translation of 200 units down, fill rectangle using RectangleF, and save the document.
// Category: Transformations
// Tags: aspose-page, dotnet, csharp, transformations
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-transformations/
// Source: https://docs.aspose.com/page/net/ps/working-with-transparency/
// Source: https://docs.aspose.com/page/net/ps/working-with-gradient/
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
        XpsDocument document = new XpsDocument();

        // Add a page to the document
        document.AddPage();

        // Define rectangle bounds
        RectangleF rect = new RectangleF(100, 100, 200, 100);

        // Create rectangle geometry
        XpsPathGeometry geometry = document.Utils.CreateRectangle(rect);

        // Apply translation of 200 units down using a matrix
        XpsMatrix matrix = document.CreateMatrix(1, 0, 0, 1, 0, 200);
        geometry.Transform = matrix;

        // Create a path from the geometry and add it to the page
        XpsPath path = document.AddPath(geometry);

        // Create a solid blue brush and assign it as fill
        XpsSolidColorBrush brush = document.CreateSolidColorBrush(Color.Blue);
        path.Fill = brush;

        // Save the document
        string outputPath = "output.xps";
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
