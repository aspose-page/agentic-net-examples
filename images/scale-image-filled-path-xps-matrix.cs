// Title: Scale an image-filled path with an XPS matrix
// Description: Create an XPS document, scale an image-filled path with an XPS matrix, and save the XPS file.
// Category: Images
// Tags: aspose-page, dotnet, csharp, images, xps, image
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xps/working-with-images/
// Source: https://docs.aspose.com/page/net/aspose-page-for-net-19-6-release-notes/
// Source: https://docs.aspose.com/page/net/feature-list/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.Drawing;
using Aspose.Page.XPS;
using Aspose.Page.XPS.XpsModel;

class Program
{
    static void Main()
    {
        // Create a new empty XPS document
        var document = new XpsDocument();

        // Define the rectangle where the image will be placed (original size)
        RectangleF imageRect = new RectangleF(0, 0, 300, 200);

        // Create a scaling matrix (e.g., 50% size)
        XpsMatrix scaleMatrix = document.CreateMatrix(1, 0, 0, 1, 0, 0);
        scaleMatrix.Scale(0.5f, 0.5f);

        // Apply the scaling matrix to the rectangle to obtain the scaled bounds
        RectangleF scaledRect = scaleMatrix.Transform(imageRect);

        // Create an image path using a sample image from the data folder
        // Cast 0 to ImageMode to use the default mode (since the enum member may differ across versions)
        XpsPath imagePath = document.Utils.CreateImage(
            "data/sample.png",
            scaledRect,
            (ImageMode)0);

        // Add the image path to the document's active page canvas
        XpsCanvas canvas = document.AddCanvas();
        canvas.Add(imagePath);

        // Save the XPS document
        string outputPath = "scaled_image.xps";
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
