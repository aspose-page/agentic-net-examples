// Title: Add an image via XpsPath
// Description: Create a new XPS document, add an image via XpsPath, and save to a specified file path.
// Category: Images
// Tags: aspose-page, dotnet, csharp, images, xps, image
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xps/working-with-images/
// Source: https://docs.aspose.com/page/net/xps/working-with-transparency/
// Source: https://docs.aspose.com/page/net/convert/xps-to-png/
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
        // Create a new empty XPS document
        var document = new XpsDocument();

        // Path to the source image (must exist in the data folder)
        string imagePath = "data/sample.jpg";

        // Define the rectangle where the image will be placed
        var rect = new RectangleF(0, 0, 300, 200);

        // Create an XpsPath that contains the image
        XpsPath imageXpsPath = document.Utils.CreateImage(imagePath, rect, ImageMode.FitToBox);

        // Add a canvas to the active page and place the image path on it
        XpsCanvas canvas = document.AddCanvas();
        canvas.AddPath(imageXpsPath.Data);

        // Save the XPS document
        string outputPath = "output.xps";
        document.Save(outputPath);

        Console.WriteLine($"Saved {outputPath}");
    }
}
