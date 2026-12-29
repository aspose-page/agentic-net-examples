// Title: Configure XpsMatrix for image skew
// Description: Create a new XPS document, configure XpsMatrix for image skew, add image via XpsPath, and save.
// Category: Images
// Tags: aspose-page, dotnet, csharp, images, xps, image
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xps/working-with-images/
// Source: https://docs.aspose.com/page/net/xps/working-with-gradient/
// Source: https://docs.aspose.com/page/net/xps/working-with-transparency/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.Drawing;
using Aspose.Page.XPS;
using Aspose.Page.XPS.XpsModel;
using Aspose.Page.XPS.Presentation.Image;

class Program
{
    static void Main()
    {
        // Create a new XPS document (default page is created)
        var document = new XpsDocument();

        // Define the rectangle where the image will be placed
        var imageRect = new RectangleF(0, 0, 300, 200);

        // Path to the source image (provided in the data folder)
        string imagePath = "data/sample.jpg";

        // Create an XpsPath that contains the image
        XpsPath imagePathElement = document.Utils.CreateImage(imagePath, imageRect, ImageMode.FitToBox);

        // Create a matrix and apply a skew transformation
        // Start with identity matrix
        XpsMatrix matrix = document.CreateMatrix(1, 0, 0, 1, 0, 0);
        // Skew by 20 degrees horizontally and 10 degrees vertically
        matrix.Skew(20.0, 10.0);

        // Assign the transform to the image path
        imagePathElement.RenderTransform = matrix;

        // Add the image path to the active page
        document.Add(imagePathElement);

        // Save the XPS document
        string outputPath = "output.xps";
        document.Save(outputPath);

        Console.WriteLine($"Saved {outputPath}");
    }
}
