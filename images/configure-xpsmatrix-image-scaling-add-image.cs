// Title: Configure XpsMatrix for image scaling
// Description: Create a new XPS document, configure XpsMatrix for image scaling, add image via XpsPath, and save.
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
using Aspose.Page.XPS;
using Aspose.Page.XPS.XpsModel;

class Program
{
    static void Main()
    {
        // Create a new empty XPS document with a default page
        var document = new XpsDocument();
        var page = document.AddPage(true);

        // Define the image rectangle (position and size)
        var imageRect = new RectangleF(0, 0, 200, 150);

        // Create an XpsPath that contains the image
        var imagePath = document.Utils.CreateImage("data/sample.png", imageRect, ImageMode.FitToBox);

        // Create a matrix and apply scaling (e.g., 1.5x in both directions)
        var matrix = document.CreateMatrix(1, 0, 0, 1, 0, 0);
        matrix.Scale(1.5f, 1.5f);

        // Assign the transform to the image path
        imagePath.RenderTransform = matrix;

        // Add the image path to the active page
        document.Add(imagePath);

        // Save the XPS document
        string outputPath = "output.xps";
        document.Save(outputPath);

        Console.WriteLine($"Saved {outputPath}");
    }
}
