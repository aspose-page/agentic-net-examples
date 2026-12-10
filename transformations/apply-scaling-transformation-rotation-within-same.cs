// Title: Apply scaling transformation
// Description: Apply scaling transformation, then rotation within same graphics state, fill rectangle, restore state, and save document.
// Category: Transformations
// Tags: aspose-page, dotnet, csharp, transformations
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-transformations/
// Source: https://docs.aspose.com/page/net/ps/working-with-clips/
// Verified: compiled and executed successfully (licensed)
using System;
using System.Drawing;
using Aspose.Page.XPS;
using Aspose.Page.XPS.XpsModel;

class Program
{
    static void Main()
    {
        // Create a new XPS document
        using (var document = new XpsDocument())
        {
            // Define a rectangle geometry
            RectangleF rect = new RectangleF(100, 100, 200, 150);
            XpsPathGeometry geometry = document.Utils.CreateRectangle(rect);

            // Add the rectangle as a path to the document
            XpsPath path = document.AddPath(geometry);

            // Create a solid red brush and assign it to the path fill
            XpsSolidColorBrush brush = document.CreateSolidColorBrush(Color.Red);
            path.Fill = brush;

            // Create an identity matrix
            XpsMatrix matrix = document.CreateMatrix(1, 0, 0, 1, 0, 0);

            // Apply scaling (0.5 in X, 0.75 in Y)
            matrix.Scale(0.5f, 0.75f);

            // Apply rotation of 45 degrees
            matrix.Rotate(45f);

            // Assign the combined transform to the path
            path.RenderTransform = matrix;

            // Save the document
            string outputPath = "output.xps";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
