// Title: Add an image via XpsPath
// Description: Create a new XPS document, add an image via XpsPath, and save with default options.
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
using Aspose.Page.XPS.XpsModel;

class Program
{
    static void Main()
    {
        // Create a new empty XPS document
        var document = new XpsDocument();

        // Path to the source image (must exist in the data folder)
        string imagePath = Path.Combine("data", "sample.jpg");

        // Define the rectangle where the image will be placed
        var rect = new RectangleF(0, 0, 300, 200);

        // Create an XpsPath that contains the image
        XpsPath imagePathElement = document.Utils.CreateImage(imagePath, rect, ImageMode.FitToBox);

        // Add a canvas to the active page and place the image on it
        XpsCanvas canvas = document.AddCanvas();
        canvas.Add(imagePathElement);

        // Save the XPS document
        string outputPath = "output.xps";
        document.Save(outputPath);

        Console.WriteLine($"Saved {outputPath}");
    }
}
