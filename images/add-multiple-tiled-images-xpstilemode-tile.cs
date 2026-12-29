// Title: Add multiple tiled images using XpsTileMode
// Description: Create a new XPS document, add multiple tiled images using XpsTileMode.Tile and distinct XpsMatrix values, and save.
// Category: Images
// Tags: aspose-page, dotnet, csharp, images, xps
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xps/working-with-images/
// Source: https://docs.aspose.com/page/net/aspose-page-for-net-19-6-release-notes/
// Source: https://docs.aspose.com/page/net/feature-list/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using System.Drawing;
using Aspose.Page.XPS;
using Aspose.Page.XPS.XpsModel;

class Program
{
    static void Main()
    {
        // Path to the source image (provided in the data folder)
        string imagePath = Path.Combine("data", "sample.jpg");

        // Create a new XPS document with a default page
        var document = new XpsDocument();
        document.AddPage(); // adds a page and makes it active

        // Add a canvas to the active page
        var canvas = document.AddCanvas();

        // Common viewbox and viewport for the image brush (use full image)
        var viewBox = new RectangleF(0, 0, 1, 1);
        var viewPort = new RectangleF(0, 0, 200, 200);

        // First tiled image with identity matrix
        var brush1 = document.CreateImageBrush(imagePath, viewBox, viewPort);
        brush1.TileMode = XpsTileMode.Tile;
        brush1.Transform = document.CreateMatrix(1, 0, 0, 1, 0, 0); // identity

        var rect1 = document.Utils.CreateRectangle(new RectangleF(0, 0, 400, 400));
        var path1 = document.CreatePath(rect1);
        path1.Fill = brush1;
        canvas.Add(path1);

        // Second tiled image with scaling and translation
        var brush2 = document.CreateImageBrush(imagePath, viewBox, viewPort);
        brush2.TileMode = XpsTileMode.Tile;
        brush2.Transform = document.CreateMatrix(0.5f, 0, 0, 0.5f, 100, 100); // scale 0.5 and translate

        var rect2 = document.Utils.CreateRectangle(new RectangleF(0, 0, 400, 400));
        var path2 = document.CreatePath(rect2);
        path2.Fill = brush2;
        canvas.Add(path2);

        // Third tiled image with rotation
        var brush3 = document.CreateImageBrush(imagePath, viewBox, viewPort);
        brush3.TileMode = XpsTileMode.Tile;
        var matrix3 = document.CreateMatrix(1, 0, 0, 1, 0, 0);
        matrix3.Rotate(45);
        brush3.Transform = matrix3; // rotate 45 degrees

        var rect3 = document.Utils.CreateRectangle(new RectangleF(0, 0, 400, 400));
        var path3 = document.CreatePath(rect3);
        path3.Fill = brush3;
        canvas.Add(path3);

        // Save the XPS document
        string outputPath = "output.xps";
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
