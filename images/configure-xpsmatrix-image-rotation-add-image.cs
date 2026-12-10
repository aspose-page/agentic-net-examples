// Title: Configure XpsMatrix for image rotation
// Description: Create a new XPS document, configure XpsMatrix for image rotation, add image via XpsPath, and save.
// Category: Images
// Tags: aspose-page, dotnet, csharp, images, xps, image
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xps/working-with-images/
// Source: https://docs.aspose.com/page/net/convert/xps-to-png/
// Source: https://docs.aspose.com/page/net/convert/xps-to-bmp/
// Verified: compiled and executed successfully (licensed)
using System;
using System.Drawing;
using Aspose.Page.XPS;
using Aspose.Page.XPS.XpsModel;
using Aspose.Page.XPS.Presentation.Image;

class Program
{
    static void Main()
    {
        // Create a new empty XPS document (default page is created)
        var document = new XpsDocument();

        // Add a canvas to the active page
        var canvas = document.AddCanvas();

        // Define the rectangle where the image will be placed
        var rect = new RectangleF(100, 100, 200, 200);

        // Create an image path (XpsPath) using a sample image
        var imagePath = document.Utils.CreateImage("data/sample.jpg", rect, ImageMode.FitToBox);

        // Obtain the geometry of the image path
        var geometry = imagePath.Data;

        // Create an identity matrix and rotate it 45 degrees
        var matrix = document.CreateMatrix(1, 0, 0, 1, 0, 0);
        matrix.Rotate(45);

        // Apply the rotation matrix to the image geometry
        geometry.Transform = matrix;

        // Add the transformed image geometry to the canvas
        canvas.AddPath(geometry);

        // Save the XPS document
        string outputPath = "rotated_image.xps";
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
