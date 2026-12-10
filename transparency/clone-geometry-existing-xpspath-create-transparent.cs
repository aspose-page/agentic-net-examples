// Title: Clone geometry from an existing XpsPath to create a transparent path
// Description: Load an XPS document, clone geometry from an existing XpsPath to create a transparent path, then save.
// Category: Transparency
// Tags: aspose-page, dotnet, csharp, transparency, xps
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xps/working-with-transparency/
// Source: https://docs.aspose.com/page/net/xps/working-with-images/
// Source: https://docs.aspose.com/page/net/xps/working-with-gradient/
// Verified: compiled and executed successfully (licensed)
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

        // Create a rectangle geometry
        var rectGeometry = document.Utils.CreateRectangle(new RectangleF(100, 100, 200, 100));

        // Add the original path to the document
        var originalPath = document.AddPath(rectGeometry);
        originalPath.Fill = document.CreateSolidColorBrush(Color.Red);
        originalPath.Stroke = document.CreateSolidColorBrush(Color.Black);
        originalPath.StrokeThickness = 2;

        // Clone the geometry of the original path
        var clonedGeometry = (XpsPathGeometry)originalPath.Data.Clone();

        // Add a new path with the cloned geometry and make it transparent
        var transparentPath = document.AddPath(clonedGeometry);
        transparentPath.Fill = document.CreateSolidColorBrush(Color.FromArgb(0, 255, 0, 0)); // fully transparent
        transparentPath.Stroke = document.CreateSolidColorBrush(Color.Blue);
        transparentPath.StrokeThickness = 2;

        // Save the XPS document
        string outputPath = "output.xps";
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
