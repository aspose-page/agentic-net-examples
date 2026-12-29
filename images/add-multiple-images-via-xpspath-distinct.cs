// Title: Add multiple images via XpsPath with distinct XpsMatrix placements
// Description: Create a new XPS document, add multiple images via XpsPath with distinct XpsMatrix placements, and save.
// Category: Images
// Tags: aspose-page, dotnet, csharp, images, xps
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xps/working-with-images/
// Source: https://docs.aspose.com/page/net/xps/working-with-gradient/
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
        // Create a new XPS document
        var document = new XpsDocument();

        // Add a page to the document (default size)
        XpsPage page = document.AddPage();

        // Add a canvas to the current page
        XpsCanvas canvas = document.AddCanvas();

        // Define image files and their placements
        var images = new[]
        {
            new { Path = "data/sample.jpg", OffsetX = 0f,  OffsetY = 0f },
            new { Path = "data/sample.png", OffsetX = 250f, OffsetY = 0f },
            new { Path = "data/sample.tif", OffsetX = 0f,  OffsetY = 250f },
            new { Path = "data/sample.gif", OffsetX = 250f, OffsetY = 250f }
        };

        // Size for each image (width x height)
        const float imageWidth = 200f;
        const float imageHeight = 200f;

        foreach (var img in images)
        {
            // Create an image path at origin with given size
            XpsPath imagePath = document.Utils.CreateImage(
                img.Path,
                new RectangleF(0, 0, imageWidth, imageHeight),
                ImageMode.FitToBox);

            // Create a translation matrix for placement
            XpsMatrix matrix = document.CreateMatrix(
                1, 0,   // M11, M12
                0, 1,   // M21, M22
                img.OffsetX, img.OffsetY); // M31, M32

            // Apply the matrix to the image geometry
            imagePath.Data.Transform = matrix;

            // Add the image path to the canvas
            canvas.Add(imagePath);
        }

        // Save the XPS document
        string outputPath = "output.xps";
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
