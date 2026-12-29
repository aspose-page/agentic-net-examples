// Title: Add an image using XpsPath with XpsImageBrush
// Description: Create a new XPS document, add an image using XpsPath with XpsImageBrush, configure opacity, and save.
// Category: Images
// Tags: aspose-page, dotnet, csharp, images, xps, image
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xps/working-with-images/
// Source: https://docs.aspose.com/page/net/xps/working-with-transparency/
// Source: https://docs.aspose.com/page/net/xps/working-with-gradient/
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
        string imagePath = Path.Combine("data", "sample.jpg");
        string outputPath = "output.xps";

        using (var document = new XpsDocument())
        {
            // Add a canvas to the active page
            XpsCanvas canvas = document.AddCanvas();

            // Create XPS image resource
            XpsImage xpsImage = document.CreateImage(imagePath);

            // Define destination rectangle (position and size on page)
            RectangleF destRect = new RectangleF(100, 100, 300, 200);
            // Use same size for source rectangle (maps whole image)
            RectangleF srcRect = new RectangleF(0, 0, destRect.Width, destRect.Height);

            // Create an image brush
            XpsImageBrush imageBrush = document.CreateImageBrush(xpsImage, destRect, srcRect);

            // Create rectangle geometry
            var rectGeometry = document.Utils.CreateRectangle(destRect);

            // Add path to canvas and set its fill
            XpsPath path = canvas.AddPath(rectGeometry);
            path.Fill = imageBrush;

            // Configure opacity using a semi‑transparent solid color brush as opacity mask
            XpsSolidColorBrush opacityMask = document.CreateSolidColorBrush(Color.FromArgb(128, 255, 255, 255));
            path.OpacityMask = opacityMask;

            // Save the XPS document
            document.Save(outputPath);
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
