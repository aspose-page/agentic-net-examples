// Title: Configure XpsMatrix for image rotation
// Description: Create a new XPS document, configure XpsMatrix for image rotation, add image via XpsPath, and save.
// Category: Images
// Tags: aspose-page, dotnet, csharp, images, xps, image
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xps/working-with-images/
// Source: https://docs.aspose.com/page/net/convert/xps-to-png/
// Source: https://docs.aspose.com/page/net/convert/xps-to-bmp/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.Drawing;
using Aspose.Page.XPS;
using Aspose.Page.XPS.XpsModel;

class Program
{
    static void Main()
    {
        // Create a simple bitmap image and save it to a temporary file
        string tempImagePath = "temp.png";
        using (var bmp = new Bitmap(100, 100))
        {
            for (int y = 0; y < bmp.Height; y++)
            {
                for (int x = 0; x < bmp.Width; x++)
                {
                    bmp.SetPixel(x, y, Color.Blue);
                }
            }
            bmp.Save(tempImagePath);
        }

        // Create a new empty XPS document (with a default page)
        var document = new XpsDocument();

        // Define the rectangle where the image will be placed
        var imageRect = new RectangleF(100, 100, 200, 200);

        // Create an XpsPath that contains the image
        XpsPath imagePath = document.Utils.CreateImage(tempImagePath, imageRect, ImageMode.FitToBox);

        // Create a matrix and rotate it (e.g., 45 degrees)
        XpsMatrix matrix = document.CreateMatrix(1, 0, 0, 1, 0, 0);
        matrix.Rotate(45);

        // Apply the rotation matrix to the image geometry
        imagePath.Data.Transform = matrix;

        // Add the image path to the active page
        document.AddPath(imagePath.Data);

        // Save the XPS document
        string outputPath = "rotated_image.xps";
        document.Save(outputPath);

        Console.WriteLine($"Saved {outputPath}");
    }
}
