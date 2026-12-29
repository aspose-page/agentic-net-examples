// Title: Apply an image‑based opacity mask to a rectangular path
// Description: Load an XPS document, apply an image‑based opacity mask to a rectangular path, then save.
// Category: Transparency
// Tags: aspose-page, dotnet, csharp, transparency, xps, image
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xps/working-with-transparency/
// Source: https://docs.aspose.com/page/net/xps/working-with-images/
// Source: https://docs.aspose.com/page/net/aspose-page-for-net-19-6-release-notes/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.Drawing;
using Aspose.Page.XPS;
using Aspose.Page.XPS.XpsModel;

class Program
{
    static void Main()
    {
        string inputPath = "data/sample.xps";
        string maskImagePath = "data/sample.transparent.png";
        string outputPath = "output.xps";

        try
        {
            // Load existing XPS document
            var document = new XpsDocument(inputPath);

            // Activate the first page
            document.SelectActivePage(1);

            // Create a rectangle geometry (200x200 at position 100,100)
            RectangleF rect = new RectangleF(100f, 100f, 200f, 200f);
            XpsPathGeometry rectGeometry = document.Utils.CreateRectangle(rect);

            // Add the rectangle path to the active page
            XpsPath rectPath = document.AddPath(rectGeometry);

            // Fill the rectangle with a solid color
            rectPath.Fill = document.CreateSolidColorBrush(Color.FromArgb(255, 0, 120, 215));

            // Create an image brush from the mask image
            // Viewbox and viewport are set to the size of the image (assumed 100x100 for simplicity)
            RectangleF viewbox = new RectangleF(0f, 0f, 100f, 100f);
            RectangleF viewport = new RectangleF(0f, 0f, 100f, 100f);
            XpsImageBrush maskBrush = document.CreateImageBrush(maskImagePath, viewbox, viewport);

            // Apply the image brush as an opacity mask to the rectangle path
            rectPath.OpacityMask = maskBrush;

            // Save the modified XPS document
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
