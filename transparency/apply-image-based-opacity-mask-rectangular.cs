// Title: Apply an image‑based opacity mask to a rectangular path
// Description: Load an XPS document, apply an image‑based opacity mask to a rectangular path, then save.
// Category: Transparency
// Tags: aspose-page, dotnet, csharp, transparency, xps, image
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xps/working-with-transparency/
// Source: https://docs.aspose.com/page/net/xps/working-with-images/
// Source: https://docs.aspose.com/page/net/aspose-page-for-net-19-6-release-notes/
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
            // Create a new XPS document with a default page
            var document = new XpsDocument();

            // Define a rectangle geometry
            var rect = new RectangleF(100, 100, 200, 150);
            var rectGeometry = document.Utils.CreateRectangle(rect);

            // Add the rectangle path to the document
            var rectPath = document.AddPath(rectGeometry);
            rectPath.Fill = document.CreateSolidColorBrush(Color.Blue);

            // Create an image brush from a sample image to use as opacity mask
            string imagePath = "data/sample.png";
            var viewbox = new RectangleF(0, 0, 1, 1);
            var viewport = rect; // match the rectangle size
            var imageBrush = document.CreateImageBrush(imagePath, viewbox, viewport);

            // Apply the image brush as an opacity mask
            rectPath.OpacityMask = imageBrush;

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
