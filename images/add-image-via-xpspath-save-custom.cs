// Title: Add an image via XpsPath
// Description: Create a new XPS document, add an image via XpsPath, and save to a custom output stream.
// Category: Images
// Tags: aspose-page, dotnet, csharp, images, xps, image
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xps/working-with-images/
// Source: https://docs.aspose.com/page/net/convert/xps-to-png/
// Source: https://docs.aspose.com/page/net/convert/xps-to-jpg/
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
        // Path to the source image (must exist in the data folder)
        string sourceImage = Path.Combine("data", "sample.jpg");

        // Define the rectangle where the image will be placed
        RectangleF rect = new RectangleF(0, 0, 200, 200);

        // Create a new XPS document with a default page
        var document = new XpsDocument();

        // Add a canvas to the active page
        var canvas = document.AddCanvas();

        // Create an XpsPath that contains the image
        var imagePath = document.Utils.CreateImage(sourceImage, rect, ImageMode.FitToBox);

        // Add the image path to the canvas
        canvas.Add(imagePath);

        // Save the document to a custom output stream (file stream)
        string outputPath = "output.xps";
        using (var stream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
        {
            document.Save(stream);
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
