// Title: Use RectangleF to define rectangle
// Description: Use RectangleF to define rectangle, apply rotation, set current paint color to green, fill rectangle, and save document.
// Category: Transformations
// Tags: aspose-page, dotnet, csharp, transformations
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-transformations/
// Source: https://docs.aspose.com/page/net/ps/working-with-transparency/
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
        using (var document = new XpsDocument())
        {
            // Define a rectangle using RectangleF
            var rect = new RectangleF(100, 100, 200, 100);

            // Create rectangle geometry
            XpsPathGeometry geometry = document.Utils.CreateRectangle(rect);

            // Add the geometry as a path to the document
            XpsPath path = document.AddPath(geometry);

            // Set the fill brush to solid green
            var greenBrush = document.CreateSolidColorBrush(Color.Green);
            path.Fill = greenBrush;

            // Apply rotation of 45 degrees around the rectangle center
            var center = new PointF(rect.X + rect.Width / 2f, rect.Y + rect.Height / 2f);
            var matrix = document.CreateMatrix(1, 0, 0, 1, 0, 0); // identity matrix
            matrix.RotateAround(45f, center);
            path.RenderTransform = matrix;

            // Save the document
            string outputPath = "output.xps";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
