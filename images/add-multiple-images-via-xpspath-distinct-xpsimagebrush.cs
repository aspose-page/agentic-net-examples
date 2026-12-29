// Title: Add multiple images via XpsPath with distinct XpsImageBrush settings
// Description: Create a new XPS document, add multiple images via XpsPath with distinct XpsImageBrush settings, and save.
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
        // Create a new empty XPS document
        var document = new XpsDocument();

        // First image
        var image1 = document.CreateImage("data/sample.jpg");
        var sourceRect1 = new RectangleF(0, 0, 100, 100);
        var viewRect1 = new RectangleF(0, 0, 200, 200);
        var brush1 = document.CreateImageBrush(image1, sourceRect1, viewRect1);
        var geometry1 = document.Utils.CreateRectangle(viewRect1);
        var path1 = document.CreatePath(geometry1);
        path1.Fill = brush1;
        document.Add(path1);

        // Second image with different positioning and scaling
        var image2 = document.CreateImage("data/sample.png");
        var sourceRect2 = new RectangleF(0, 0, 100, 100);
        var viewRect2 = new RectangleF(250, 0, 150, 150);
        var brush2 = document.CreateImageBrush(image2, sourceRect2, viewRect2);
        var geometry2 = document.Utils.CreateRectangle(viewRect2);
        var path2 = document.CreatePath(geometry2);
        path2.Fill = brush2;
        document.Add(path2);

        // Third image with another size
        var image3 = document.CreateImage("data/sample.tif");
        var sourceRect3 = new RectangleF(0, 0, 100, 100);
        var viewRect3 = new RectangleF(0, 250, 300, 200);
        var brush3 = document.CreateImageBrush(image3, sourceRect3, viewRect3);
        var geometry3 = document.Utils.CreateRectangle(viewRect3);
        var path3 = document.CreatePath(geometry3);
        path3.Fill = brush3;
        document.Add(path3);

        // Save the XPS document
        string outputPath = "output.xps";
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
