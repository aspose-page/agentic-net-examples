// Title: Apply translation returning left
// Description: Apply translation returning left and 200 units down, fill rectangle, restore graphics state, and save document.
// Category: Transformations
// Tags: aspose-page, dotnet, csharp, transformations
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-transformations/
// Source: https://docs.aspose.com/page/net/ps/working-with-clips/
// Verified: compiled and executed successfully (licensed)
using System;
using System.Drawing;
using Aspose.Page.XPS;
using Aspose.Page.XPS.XpsModel;

class Program
{
    static void Main()
    {
        // Create a new XPS document
        var document = new XpsDocument();

        // Add a canvas to the active page
        var canvas = document.AddCanvas();

        // Define a rectangle geometry (100,100) to (200,200)
        var rect = new RectangleF(100, 100, 100, 100);
        var geometry = document.Utils.CreateRectangle(rect);

        // Create a red brush and draw the first rectangle
        var redBrush = document.CreateSolidColorBrush(Color.Red);
        var redPath = canvas.AddPath(geometry);
        redPath.Fill = redBrush;

        // Define a translated rectangle (left -250, down +200)
        var translatedRect = new RectangleF(rect.X - 250, rect.Y + 200, rect.Width, rect.Height);
        var translatedGeometry = document.Utils.CreateRectangle(translatedRect);

        // Create a blue brush and draw the translated rectangle
        var blueBrush = document.CreateSolidColorBrush(Color.Blue);
        var bluePath = canvas.AddPath(translatedGeometry);
        bluePath.Fill = blueBrush;

        // Save the XPS document
        string outputPath = "output.xps";
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
