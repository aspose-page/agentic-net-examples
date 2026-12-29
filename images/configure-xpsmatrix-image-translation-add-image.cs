// Title: Configure XpsMatrix for image translation
// Description: Create a new XPS document, configure XpsMatrix for image translation, add image via XpsPath, and save.
// Category: Images
// Tags: aspose-page, dotnet, csharp, images, xps, image
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xps/working-with-images/
// Source: https://docs.aspose.com/page/net/convert/xps-to-png/
// Source: https://docs.aspose.com/page/net/ps/working-with-images/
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

        // Path to the source image (must exist in the data folder)
        string imagePath = "data/sample.jpg";

        // Define the rectangle where the image will be placed before transformation
        var rect = new RectangleF(0, 0, 200, 200);

        // Create an XpsPath that contains the image
        var xpsImagePath = document.Utils.CreateImage(imagePath, rect, ImageMode.FitToBox);

        // Create an identity matrix and apply translation
        var matrix = document.CreateMatrix(1, 0, 0, 1, 0, 0);
        matrix.Translate(50, 100); // translate by (50,100)

        // Assign the transformation matrix to the image path geometry
        xpsImagePath.Data.Transform = matrix;

        // Add the image path to the document's active page
        document.Add(xpsImagePath);

        // Save the XPS document
        string outputPath = "output.xps";
        document.Save(outputPath);

        Console.WriteLine($"Saved {outputPath}");
    }
}
