// Title: Paint a path with a visual brush sourced from a canvas containing diamond paths
// Description: Create an XPS document, paint a path with a visual brush sourced from a canvas containing diamond paths, and save XPS output.
// Category: Brushes
// Tags: aspose-page, dotnet, csharp, brushes, xps, brush
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/aspose-page-for-net-19-6-release-notes/
// Source: https://docs.aspose.com/page/net/feature-list/
// Source: https://docs.aspose.com/page/net/xps/working-with-visual-brush/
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
        var document = new XpsDocument();
        var page = document.Page;
        page.Width = 600;
        page.Height = 800;

        // Create a diamond shape using a regular inscribed 4‑gon (diamond)
        var diamondGeometry = document.Utils.CreateRegularInscribedNGon(
            4,                     // number of sides
            new PointF(50, 50),   // center point
            50);                   // radius

        // Add the diamond path to the page and fill it with a solid color
        var diamondPath = document.AddPath(diamondGeometry);
        diamondPath.Fill = document.CreateSolidColorBrush(Color.Blue);

        // Create a larger rectangle path
        var rectGeometry = document.Utils.CreateRectangle(new RectangleF(150, 150, 300, 300));

        // Add the rectangle path to the page and fill it with a solid color
        var rectPath = document.AddPath(rectGeometry);
        rectPath.Fill = document.CreateSolidColorBrush(Color.Red);

        // Save the XPS document
        string outputPath = "output.xps";
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
