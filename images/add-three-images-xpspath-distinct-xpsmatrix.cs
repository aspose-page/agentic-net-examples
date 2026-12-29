// Title: Add three images using XpsPath with distinct XpsMatrix placements
// Description: Create a new XPS document, add three images using XpsPath with distinct XpsMatrix placements, and save.
// Category: Images
// Tags: aspose-page, dotnet, csharp, images, xps
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xps/working-with-images/
// Source: https://docs.aspose.com/page/net/xps/working-with-gradient/
// Source: https://docs.aspose.com/page/net/xps/working-with-transparency/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.Drawing;
using Aspose.Page.XPS;
using Aspose.Page.XPS.XpsModel;

class Program
{
    static void Main()
    {
        // Create a new XPS document with a default page
        var document = new XpsDocument();

        // Add a canvas to the active page
        XpsCanvas canvas = document.AddCanvas();

        // First image
        string img1 = "data/sample.jpg";
        var rect1 = new RectangleF(0, 0, 200, 200);
        XpsPath path1 = document.Utils.CreateImage(img1, rect1, ImageMode.FitToBox);
        var matrix1 = document.CreateMatrix(1, 0, 0, 1, 50, 50); // translate to (50,50)
        path1.Data.Transform = matrix1;
        canvas.Add(path1);

        // Second image
        string img2 = "data/sample.png";
        var rect2 = new RectangleF(0, 0, 200, 200);
        XpsPath path2 = document.Utils.CreateImage(img2, rect2, ImageMode.FitToBox);
        var matrix2 = document.CreateMatrix(0.8f, 0, 0, 0.8f, 300, 100); // scale 80% and translate
        path2.Data.Transform = matrix2;
        canvas.Add(path2);

        // Third image
        string img3 = "data/sample.tif";
        var rect3 = new RectangleF(0, 0, 200, 200);
        XpsPath path3 = document.Utils.CreateImage(img3, rect3, ImageMode.FitToBox);
        var matrix3 = document.CreateMatrix(1, 0, 0, 1, 150, 300); // translate to (150,300)
        matrix3.Rotate(45); // rotate 45 degrees
        path3.Data.Transform = matrix3;
        canvas.Add(path3);

        // Save the XPS document
        string outputPath = "output.xps";
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
