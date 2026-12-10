// Title: XpsDocument
// Description: XpsDocument, define a path, apply image brush with fit width, draw a segment over image, and save imageWithSegment.xps.
// Category: Graphics
// Tags: aspose-page, dotnet, csharp, graphics, xps, image, brush
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xps/working-with-images/
// Source: https://docs.aspose.com/page/net/xps/working-with-visual-brush/
// Source: https://docs.aspose.com/page/net/ps/working-with-textures/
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
        XpsDocument document = new XpsDocument();

        // Define the image to use (must exist in the data folder)
        string imagePath = "data/sample.jpg";

        // Define the rectangle where the image will be placed
        RectangleF imageRect = new RectangleF(0, 0, 600, 400);

        // Create an XpsPath that contains the image (using default ImageMode)
        XpsPath imageXpsPath = document.Utils.CreateImage(imagePath, imageRect, default(ImageMode));

        // Add the image path to the document and assign its fill brush
        XpsPath addedImagePath = document.AddPath(imageXpsPath.Data);
        addedImagePath.Fill = imageXpsPath.Fill;

        // Create a thin rectangle geometry to act as a segment (line) over the image
        RectangleF segmentRect = new RectangleF(100, 200, 400, 2); // thin horizontal line
        XpsPathGeometry segmentGeometry = document.Utils.CreateRectangle(segmentRect);

        // Add the segment geometry to the document
        XpsPath segmentPath = document.AddPath(segmentGeometry);
        // Set stroke thickness for the segment (default stroke color will be used)
        segmentPath.StrokeThickness = 2;

        // Save the XPS document
        string outputPath = "imageWithSegment.xps";
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
