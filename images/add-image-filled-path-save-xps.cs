// Title: Add an image-filled path
// Description: Create an XPS document, add an image-filled path, save the XPS file, and then dispose of the document.
// Category: Images
// Tags: aspose-page, dotnet, csharp, images, xps, image
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xps/working-with-images/
// Source: https://docs.aspose.com/page/net/aspose-page-for-net-19-6-release-notes/
// Source: https://docs.aspose.com/page/net/convert/xps-to-png/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.Drawing;
using Aspose.Page.XPS;
using Aspose.Page.XPS.Presentation.Pdf;

class Program
{
    static void Main()
    {
        string imagePath = "data/sample.jpg";
        string outputPath = "output.xps";

        var document = new XpsDocument();

        // Define the rectangle where the image will be placed
        var rect = new RectangleF(0, 0, 200, 200);

        // Create an image-filled path using the utility method
        var imagePathElement = document.Utils.CreateImage(imagePath, rect, ImageMode.FitToBox);

        // Add the image path geometry to the document's active page
        document.AddPath(imagePathElement.Data);

        // Save the XPS document
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");

        // Dispose the document
        document.Dispose();
    }
}
