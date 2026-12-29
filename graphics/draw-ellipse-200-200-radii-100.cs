// Title: Draw a ellipse at (200
// Description: Create XpsDocument, draw a ellipse at (200,200) with radii 100 and 50, apply green fill, and save centeredEllipse.xps.
// Category: Graphics
// Tags: aspose-page, dotnet, csharp, graphics, xps
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-shapes/
// Source: https://docs.aspose.com/page/net/ps/working-with-transparency/
// Source: https://docs.aspose.com/page/net/ps/working-with-clips/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.Drawing;
using Aspose.Page.XPS;
using Aspose.Page.XPS.XpsModel;

class Program
{
    static void Main()
    {
        string outputPath = "centeredEllipse.xps";
        try
        {
            // Create a new XPS document with a default page
            var document = new XpsDocument();

            // Create an ellipse geometry centered at (200,200) with radii 100 (X) and 50 (Y)
            XpsPathGeometry ellipseGeometry = document.Utils.CreateEllipse(new PointF(200, 200), 100f, 50f);

            // Create a canvas on the active page
            XpsCanvas canvas = document.AddCanvas();

            // Add the ellipse path to the canvas
            XpsPath ellipsePath = canvas.AddPath(ellipseGeometry);

            // Create a solid green brush and assign it as the fill for the ellipse
            var greenBrush = document.CreateSolidColorBrush(Color.Green);
            ellipsePath.Fill = greenBrush;

            // Save the XPS document
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            throw;
        }
    }
}
