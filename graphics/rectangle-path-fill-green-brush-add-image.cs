// Title: Rectangle path
// Description: Create XpsDocument, rectangle path, fill with green brush, add image brush with fit width, and save rectGreenImage.xps.
// Category: Graphics
// Tags: aspose-page, dotnet, csharp, graphics, xps, image, brush
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-textures/
// Source: https://docs.aspose.com/page/net/ps/working-with-transparency/
// Source: https://docs.aspose.com/page/net/xps/working-with-images/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.Drawing;
using Aspose.Page.XPS;
using Aspose.Page.XPS.XpsModel;

class Program
{
    static void Main()
    {
        string outputPath = "rectGreenImage.xps";

        // Create a new XPS document and add a page
        var document = new XpsDocument();
        var page = document.AddPage(true);
        page.Width = 600f;
        page.Height = 800f;

        // Create a green solid brush
        var greenBrush = document.CreateSolidColorBrush(Color.Green);

        // Create a rectangle path and fill it with the green brush
        var rect = new RectangleF(100f, 100f, 400f, 300f);
        var rectGeometry = document.Utils.CreateRectangle(rect);
        var rectPath = document.CreatePath(rectGeometry);
        rectPath.Fill = greenBrush;

        // Create an image path that fits the width
        var imagePath = document.Utils.CreateImage(
            "data/sample.png",
            new RectangleF(100f, 450f, 400f, 300f),
            ImageMode.FitToWidth);

        // Add the shapes to the page via a canvas
        var canvas = document.AddCanvas();
        canvas.Add(rectPath);
        canvas.Add(imagePath);

        // Save the XPS document
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
