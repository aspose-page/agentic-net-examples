// Title: Initialize an XpsDocument
// Description: Initialize an XpsDocument, set size, draw a rectangle with a green brush and 50% opacity, and save transparentRect.xps.
// Category: Graphics
// Tags: aspose-page, dotnet, csharp, graphics, xps, brush
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-transparency/
// Source: https://docs.aspose.com/page/net/xps/working-with-transparency/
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
        // Create a new XPS document with a default page
        XpsDocument document = new XpsDocument();

        // Set page size (width and height in points)
        XpsPage page = document.Page;
        page.Width = 600f;
        page.Height = 800f;

        // Define rectangle geometry
        XpsPathGeometry rectGeometry = document.Utils.CreateRectangle(new RectangleF(100f, 100f, 200f, 150f));

        // Add the rectangle as a path to the document
        XpsPath rectPath = document.AddPath(rectGeometry);

        // Create a semi-transparent green brush (50% opacity)
        XpsSolidColorBrush greenBrush = document.CreateSolidColorBrush(Color.FromArgb(128, 0, 255, 0));

        // Apply the brush to the rectangle's fill
        rectPath.Fill = greenBrush;

        // Save the XPS document
        string outputPath = "transparentRect.xps";
        document.Save(outputPath);

        Console.WriteLine($"Saved {outputPath}");
    }
}
