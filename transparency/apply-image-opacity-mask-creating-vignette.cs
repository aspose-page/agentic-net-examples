// Title: Apply an image opacity mask creating a vignette effect on a path
// Description: Load an XPS document, apply an image opacity mask creating a vignette effect on a path, then save.
// Category: Transparency
// Tags: aspose-page, dotnet, csharp, transparency, xps, image
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xps/working-with-transparency/
// Source: https://docs.aspose.com/page/net/xps/working-with-images/
// Source: https://docs.aspose.com/page/net/xps/working-with-gradient/
// Verified: compiled and executed successfully (licensed)
using System;
using System.Drawing;
using System.IO;
using Aspose.Page.XPS;
using Aspose.Page.XPS.XpsModel;

class Program
{
    static void Main()
    {
        string inputPath = "input.xps";
        if (!File.Exists(inputPath))
        {
            var tempDoc = new XpsDocument();
            var tempPage = tempDoc.Page;
            tempPage.Width = 600;
            tempPage.Height = 800;

            var bgGeom = tempDoc.Utils.CreateRectangle(new RectangleF(0, 0, tempPage.Width, tempPage.Height));
            var bgPath = tempDoc.AddPath(bgGeom);
            // Background fill can be set here if needed

            tempDoc.Save(inputPath);
        }

        var document = new XpsDocument(inputPath);
        var page = document.Page;
        page.Width = 600;
        page.Height = 800;

        // Create an ellipse geometry and path
        var ellipseGeom = document.Utils.CreateEllipse(new PointF(300, 400), 250, 250);
        var ellipsePath = document.AddPath(ellipseGeom);

        // Fill the ellipse with a solid color (e.g., white) so the opacity mask is visible
        var solidBrush = document.CreateSolidColorBrush(Color.White);
        ellipsePath.Fill = solidBrush;

        // Create an image path that will be used as the opacity mask
        var maskPath = document.Utils.CreateImage(
            "data/sample.png",
            new RectangleF(0, 0, page.Width, page.Height),
            ImageMode.FitToBox);

        // Apply the image's fill (which is an image brush) as the opacity mask
        ellipsePath.OpacityMask = maskPath.Fill;

        string outputPath = "output.xps";
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
