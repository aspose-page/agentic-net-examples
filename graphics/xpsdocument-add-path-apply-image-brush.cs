// Title: XpsDocument
// Description: XpsDocument, add a path, apply image brush with fit width, overlay a red‑stroked pentagon, and save imageWithShape.xps.
// Category: Graphics
// Tags: aspose-page, dotnet, csharp, graphics, xps, image, brush
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xps/working-with-images/
// Source: https://docs.aspose.com/page/net/xps/working-with-visual-brush/
// Source: https://docs.aspose.com/page/net/ps/working-with-textures/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.Drawing;
using Aspose.Page.XPS;
using Aspose.Page.XPS.XpsModel;

class Program
{
    static void Main()
    {
        string inputImage = "data/sample.jpg";
        string outputXps = "imageWithShape.xps";

        var document = new XpsDocument();

        // Add image that fits to width
        var imageRect = new RectangleF(0, 0, 500, 500);
        XpsPath imagePath = document.Utils.CreateImage(inputImage, imageRect, ImageMode.FitToWidth);
        document.Add(imagePath);

        // Create a pentagon geometry
        var center = new PointF(250, 250);
        XpsPathGeometry pentagonGeometry = document.Utils.CreateRegularInscribedNGon(5, center, 200);

        // Create path for pentagon
        XpsPath pentagonPath = document.CreatePath(pentagonGeometry);
        pentagonPath.Stroke = document.CreateSolidColorBrush(Color.Red);
        pentagonPath.StrokeThickness = 2;

        document.Add(pentagonPath);

        // Save the XPS document
        document.Save(outputXps);
        Console.WriteLine($"Saved {outputXps}");
    }
}
