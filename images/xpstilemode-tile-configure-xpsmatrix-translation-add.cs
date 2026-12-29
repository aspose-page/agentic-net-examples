// Title: Set XpsTileMode
// Description: Create a new XPS document, set XpsTileMode.Tile, configure XpsMatrix for translation, add image via XpsPath, and save.
// Category: Images
// Tags: aspose-page, dotnet, csharp, images, xps, image
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xps/working-with-images/
// Source: https://docs.aspose.com/page/net/xps/working-with-transparency/
// Source: https://docs.aspose.com/page/net/aspose-page-for-net-19-6-release-notes/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.Drawing;
using Aspose.Page.XPS;
using Aspose.Page.XPS.XpsModel;
using Aspose.Page.XPS.Presentation.Image;

class Program
{
    static void Main()
    {
        // Create a new XPS document with a default page
        var document = new XpsDocument();

        // Add a canvas to the active page
        var canvas = document.AddCanvas();

        // Define the rectangle where the image will be placed
        var rect = new RectangleF(0, 0, 200, 200);

        // Path to the source image (provided in the data folder)
        string imagePath = "data/sample.jpg";

        // Create an image path using the utility method (without ImageMode)
        var imageXpsPath = document.Utils.CreateImage(imagePath, rect);

        // Obtain the image brush from the created path
        var imageBrush = imageXpsPath.Fill as XpsImageBrush;
        if (imageBrush == null)
            throw new InvalidOperationException("Failed to obtain XpsImageBrush.");

        // Set the tile mode to Tile
        imageBrush.TileMode = XpsTileMode.Tile;

        // Create a translation matrix (e.g., translate by 50 units on X and 30 units on Y)
        var translationMatrix = document.CreateMatrix(1, 0, 0, 1, 50, 30);
        imageBrush.Transform = translationMatrix;

        // Add the image path to the canvas
        canvas.Add(imageXpsPath);

        // Save the XPS document
        string outputPath = "output.xps";
        document.Save(outputPath);

        Console.WriteLine($"Saved {outputPath}");
    }
}
