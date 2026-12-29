// Title: Add an image via XpsPath
// Description: Create a new XPS document, add an image via XpsPath, and save to a specified file path.
// Category: Images
// Tags: aspose-page, dotnet, csharp, images, xps, image
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xps/working-with-images/
// Source: https://docs.aspose.com/page/net/xps/working-with-transparency/
// Source: https://docs.aspose.com/page/net/convert/xps-to-png/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.Drawing;
using Aspose.Page.XPS;
using Aspose.Page.XPS.XpsModel;

class Program
{
    static void Main()
    {
        string imagePath = "data/sample.png";
        string outputPath = "output.xps";

        var document = new XpsDocument();
        document.AddPage(true); // create and activate a page

        RectangleF rect = new RectangleF(0, 0, 300, 200);
        XpsPath imgPath = document.Utils.CreateImage(imagePath, rect, ImageMode.FitToBox);
        document.Add(imgPath); // add the image to the active page

        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
