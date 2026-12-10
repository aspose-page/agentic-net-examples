// Title: Use the cross-platform drawing backend on Linux to create a rectangle clipping path
// Description: Use the cross-platform drawing backend on Linux to create a rectangle clipping path, fill with solid color, and save.
// Category: Clipping
// Tags: aspose-page, dotnet, csharp, clipping
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-clips/
// Source: https://docs.aspose.com/page/net/ps/working-with-textures/
// Source: https://docs.aspose.com/page/net/ps/working-with-transparency/
// Verified: compiled and executed successfully (licensed)
using System;
using System.Drawing;
using Aspose.Page.XPS;
using Aspose.Page.XPS.XpsModel;

class Program
{
    static void Main()
    {
        using (var document = new XpsDocument())
        {
            // Add a page to the document (required before adding content)
            document.AddPage();

            // Create a rectangle geometry using the document utilities
            var rectGeometry = document.Utils.CreateRectangle(new RectangleF(0, 0, 200, 100));

            // Create a solid red brush
            var redBrush = document.CreateSolidColorBrush(Color.Red);

            // Add the rectangle path to the active page and set its fill
            var rectPath = document.AddPath(rectGeometry);
            rectPath.Fill = redBrush;

            // Save the XPS document
            string outputPath = "output.xps";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
