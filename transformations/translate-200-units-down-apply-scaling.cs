// Title: Translate 200 units down
// Description: Translate 200 units down, apply scaling and rotation, fill rectangle with green paint, restore graphics state, and save document.
// Category: Transformations
// Tags: aspose-page, dotnet, csharp, transformations
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-transformations/
// Verified: compiled and executed successfully (licensed)
using System;
using System.Drawing;
using Aspose.Page.XPS;
using Aspose.Page.XPS.XpsModel;

class Program
{
    static void Main()
    {
        using (var document = new XpsDocument())
        {
            // Add a page to the document
            var page = document.AddPage();

            // Create a rectangle geometry (100,100) with size 200x150
            var rectangle = document.Utils.CreateRectangle(new RectangleF(100, 100, 200, 150));

            // Build a transformation matrix: translate down 200, scale, then rotate 45 degrees
            var matrix = document.CreateMatrix(1, 0, 0, 1, 0, 0);
            matrix.Translate(0, 200);
            matrix.Scale(0.5f, 0.75f);
            matrix.Rotate(45);
            rectangle.Transform = matrix;

            // Create a path from the rectangle geometry
            var path = document.CreatePath(rectangle);

            // Create a solid green brush and assign it as the fill for the path
            var greenBrush = document.CreateSolidColorBrush(Color.Green);
            path.Fill = greenBrush;

            // Add the path to the document (page)
            document.Add(path);

            // Save the document
            const string outputPath = "output.xps";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
