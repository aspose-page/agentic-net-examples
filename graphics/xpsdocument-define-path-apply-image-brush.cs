// Title: XpsDocument
// Description: XpsDocument, define a path, apply image brush with fit width, draw a segment over image, and save imageWithSegment.xps.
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
using Aspose.Page.XPS.XpsModel;
using Aspose.Page.XPS.Features.EventBasedModifications;

class Program
{
    static void Main()
    {
        // Create a new empty XPS document
        var document = new XpsDocument();

        // Add a canvas to the active page
        var canvas = document.AddCanvas();

        // Define the image area (fit width)
        var imageRect = new RectangleF(0, 0, 300, 200);

        // Create a rectangle geometry for the image area
        var rectGeometry = document.Utils.CreateRectangle(imageRect);

        // Add the rectangle path to the canvas and fill it with an image brush
        var imagePath = canvas.AddPath(rectGeometry);
        imagePath.Fill = document.CreateImageBrush("data/sample.png", imageRect, imageRect);

        // Create a simple line geometry (segment) over the image
        var lineGeometry = document.CreatePathGeometry("M 0,0 L 300,0");
        var linePath = canvas.AddPath(lineGeometry);
        linePath.Stroke = document.CreateSolidColorBrush(Color.Red);
        linePath.StrokeThickness = 2f;

        // Save the XPS document
        string outputPath = "imageWithSegment.xps";
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
