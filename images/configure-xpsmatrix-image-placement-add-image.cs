// Title: Configure XpsMatrix for image placement
// Description: Create a new XPS document, configure XpsMatrix for image placement, add image via XpsPath, and save.
// Category: Images
// Tags: aspose-page, dotnet, csharp, images, xps, image
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xps/working-with-images/
// Source: https://docs.aspose.com/page/net/convert/xps-to-png/
// Source: https://docs.aspose.com/page/net/convert/xps-to-bmp/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.Drawing;
using System.IO;
using Aspose.Page.XPS;
using Aspose.Page.XPS.Presentation.Image;

class Program
{
    static void Main()
    {
        // Create a new empty XPS document
        var document = new XpsDocument();

        // Define the rectangle where the image will be placed (size 200x150)
        var rect = new RectangleF(0, 0, 200, 150);

        // Path to the source image (provided in the data folder)
        string imagePath = Path.Combine("data", "sample.jpg");

        // Create an XpsPath that contains the image
        var imagePathElement = document.Utils.CreateImage(imagePath, rect, ImageMode.FitToBox);

        // Create a matrix that translates the image to (100, 80) on the page
        var matrix = document.CreateMatrix(1, 0, 0, 1, 100, 80);

        // Apply the matrix to the image geometry
        imagePathElement.Data.Transform = matrix;

        // Add the image path to the document (active page)
        document.Add(imagePathElement);

        // Save the XPS document
        string outputPath = "output.xps";
        document.Save(outputPath);

        Console.WriteLine($"Saved {outputPath}");
    }
}
