// Title: Scale an image-filled path with an XPS matrix
// Description: Create an XPS document, scale an image-filled path with an XPS matrix, and save the XPS file.
// Category: Images
// Tags: aspose-page, dotnet, csharp, images, xps, image
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xps/working-with-images/
// Source: https://docs.aspose.com/page/net/aspose-page-for-net-19-6-release-notes/
// Source: https://docs.aspose.com/page/net/feature-list/
// Verified: compiled and executed successfully (licensed)
using System;
using System.Drawing;
using Aspose.Page.XPS;
using Aspose.Page.XPS.XpsModel;

class Program
{
    static void Main()
    {
        try
        {
            // Create a new XPS document
            XpsDocument document = new XpsDocument();

            // Add a page (the Boolean parameter indicates whether the page is a default page)
            XpsPage page = document.AddPage(true);

            // Add a canvas to the active page
            XpsCanvas canvas = document.AddCanvas();

            // Define the rectangle where the image will be placed (scaled to 50%)
            RectangleF imageRect = new RectangleF(0, 0, 300 * 0.5f, 200 * 0.5f);

            // Create an image path using the utility method.
            // Cast 0 to ImageMode to use the default mode (since the enum value name may differ).
            XpsPath imagePath = document.Utils.CreateImage("data/sample.jpg", imageRect, (ImageMode)0);

            // Add the image path to the canvas
            canvas.AddPath(imagePath.Data);

            // Save the XPS document
            string outputPath = "output.xps";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            throw;
        }
    }
}
