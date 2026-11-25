// Title: Configure XpsMatrix for image scaling
// Description: Create a new XPS document, configure XpsMatrix for image scaling, add image via XpsPath, and save.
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
using Aspose.Page.XPS.Presentation.Image;

class Program
{
    static void Main()
    {
        // Create a new empty XPS document with a default page
        var document = new XpsDocument();

        // Add a canvas to the active page
        var canvas = document.AddCanvas();

        // Define the rectangle where the image will be placed
        var rect = new RectangleF(0, 0, 100, 100);

        // Create an image path from a sample image file
        var imagePath = document.Utils.CreateImage("data/sample.jpg", rect, ImageMode.FitToBox);

        // Create a scaling matrix (double size)
        var matrix = document.CreateMatrix(1, 0, 0, 1, 0, 0);
        matrix.Scale(2.0f, 2.0f);

        // Apply the matrix to the image geometry
        imagePath.Data.Transform = matrix;

        // Add the image geometry (with transform) to the canvas
        canvas.AddPath(imagePath.Data);

        // Save the XPS document
        string outputPath = "output.xps";
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
