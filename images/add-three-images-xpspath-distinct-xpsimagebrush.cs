// Title: Add three images using XpsPath with distinct XpsImageBrush settings
// Description: Create a new XPS document, add three images using XpsPath with distinct XpsImageBrush settings, and save.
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

        // First image
        var image1 = document.CreateImage("data/sample.jpg");
        var destRect1 = new RectangleF(50, 50, 200, 150);
        var brush1 = document.CreateImageBrush(image1,
            new RectangleF(0, 0, destRect1.Width, destRect1.Height), destRect1);
        var geom1 = document.Utils.CreateRectangle(destRect1);
        var path1 = document.AddPath(geom1);
        path1.Fill = brush1;
        path1.Opacity = 1.0f;

        // Second image
        var image2 = document.CreateImage("data/sample.png");
        var destRect2 = new RectangleF(300, 70, 180, 120);
        var brush2 = document.CreateImageBrush(image2,
            new RectangleF(0, 0, destRect2.Width, destRect2.Height), destRect2);
        var geom2 = document.Utils.CreateRectangle(destRect2);
        var path2 = document.AddPath(geom2);
        path2.Fill = brush2;
        path2.Opacity = 0.7f;

        // Third image
        var image3 = document.CreateImage("data/sample.tif");
        var destRect3 = new RectangleF(100, 250, 220, 160);
        var brush3 = document.CreateImageBrush(image3,
            new RectangleF(0, 0, destRect3.Width, destRect3.Height), destRect3);
        var geom3 = document.Utils.CreateRectangle(destRect3);
        var path3 = document.AddPath(geom3);
        path3.Fill = brush3;
        path3.Opacity = 0.4f;

        // Save the XPS document
        string outputPath = "output.xps";
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
