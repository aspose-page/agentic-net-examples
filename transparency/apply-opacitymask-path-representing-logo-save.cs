// Title: Apply OpacityMask to a path representing a logo
// Description: Load an XPS document, apply OpacityMask to a path representing a logo, then save.
// Category: Transparency
// Tags: aspose-page, dotnet, csharp, transparency, xps
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xps/working-with-transparency/
// Source: https://docs.aspose.com/page/net/xps/working-with-images/
// Source: https://docs.aspose.com/page/net/merge/xps/
// Verified: compiled and executed successfully (licensed)
using System;
using System.Drawing;
using Aspose.Page.XPS;
using Aspose.Page.XPS.XpsModel;

class Program
{
    static void Main()
    {
        // Create a new XPS document with a default page
        using (var document = new XpsDocument())
        {
            // Get the active page
            var page = document.Page;

            // Define a rectangle geometry for the logo
            var rect = new RectangleF(100, 100, 200, 200);
            var rectGeometry = document.Utils.CreateRectangle(rect);

            // Add the rectangle path to the page
            var logoPath = document.AddPath(rectGeometry);
            logoPath.Fill = document.CreateSolidColorBrush(Color.Blue);
            logoPath.Stroke = null;

            // Create an image brush to be used as opacity mask
            var maskBrush = document.CreateImageBrush("data/sample.png", rect, rect);

            // Apply the image brush as the opacity mask
            logoPath.OpacityMask = maskBrush;

            // Save the XPS document
            string outputPath = "output.xps";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
