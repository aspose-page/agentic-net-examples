// Title: XpsDocument
// Description: XpsDocument, add image brush to a path with fit width, draw a circle overlapping image, and save imageAndCircle.xps.
// Category: Graphics
// Tags: aspose-page, dotnet, csharp, graphics, xps, image, brush
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xps/working-with-images/
// Source: https://docs.aspose.com/page/net/xps/working-with-visual-brush/
// Source: https://docs.aspose.com/page/net/ps/working-with-textures/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.Drawing;
using Aspose.Page.XPS;
using Aspose.Page.XPS.Presentation.Image;

class Program
{
    static void Main()
    {
        // Create a new XPS document with a default page
        var document = new XpsDocument();

        // Define the rectangle where the image will be placed
        var imageRect = new RectangleF(0, 0, 300, 200);

        // Add the image using FitToWidth mode
        // The image file is taken from the provided data folder
        var imagePath = "data/sample.jpg";
        var imagePathElement = document.Utils.CreateImage(imagePath, imageRect, ImageMode.FitToWidth);
        // The created XpsPath is automatically added to the active page

        // Create a circle that overlaps the image
        var circleCenter = new PointF(150, 100);
        var circleRadius = 60f;
        var circleGeometry = document.Utils.CreateCircle(circleCenter, circleRadius);
        var circlePath = document.AddPath(circleGeometry);
        circlePath.Fill = document.CreateSolidColorBrush(Color.FromArgb(128, 255, 0, 0)); // semi‑transparent red

        // Save the XPS document
        var outputPath = "imageAndCircle.xps";
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
