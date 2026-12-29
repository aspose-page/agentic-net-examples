// Title: Use a blue‑hue image as opacity mask for a rectangular path
// Description: Load an XPS document, use a blue‑hue image as opacity mask for a rectangular path, then save.
// Category: Transparency
// Tags: aspose-page, dotnet, csharp, transparency, xps, image
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xps/working-with-transparency/
// Source: https://docs.aspose.com/page/net/ps/working-with-clips/
// Source: https://docs.aspose.com/page/net/xps/working-with-images/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.Drawing;
using Aspose.Page.XPS;

class Program
{
    static void Main()
    {
        // Load existing XPS document
        using var doc = new XpsDocument("data/sample.xps");

        // Create a blue mask image without using GDI+ drawing
        string maskImagePath = "blueMask.png";
        int imgWidth = 100;
        int imgHeight = 100;
        using (var bmp = new Bitmap(imgWidth, imgHeight))
        {
            for (int y = 0; y < imgHeight; y++)
            {
                for (int x = 0; x < imgWidth; x++)
                {
                    bmp.SetPixel(x, y, Color.Blue);
                }
            }
            bmp.Save(maskImagePath);
        }

        // Create rectangle geometry
        var rectGeometry = doc.Utils.CreateRectangle(new RectangleF(100, 100, 200, 150));

        // Add rectangle path to the active page
        var rectPath = doc.AddPath(rectGeometry);

        // Set a solid fill for the rectangle
        rectPath.Fill = doc.CreateSolidColorBrush(Color.Red);

        // Create an image brush from the blue mask image
        var maskBrush = doc.CreateImageBrush(maskImagePath, new RectangleF(0, 0, 1, 1), new RectangleF(0, 0, 1, 1));

        // Apply the image as an opacity mask
        rectPath.OpacityMask = maskBrush;

        // Save the modified XPS document
        string outputPath = "output.xps";
        doc.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
