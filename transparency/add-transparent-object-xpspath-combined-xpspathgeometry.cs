// Title: Add a transparent object using XpsPath combined with XpsPathGeometry
// Description: Load an XPS document, add a transparent object using XpsPath combined with XpsPathGeometry, then save.
// Category: Transparency
// Tags: aspose-page, dotnet, csharp, transparency, xps
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xps/working-with-transparency/
// Source: https://docs.aspose.com/page/net/xps/working-with-images/
// Source: https://docs.aspose.com/page/net/xps/working-with-gradient/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.Drawing;
using Aspose.Page.XPS;

class Program
{
    static void Main()
    {
        string inputPath = "input.xps";
        // Create a simple XPS document to load later
        var creator = new XpsDocument();
        var baseGeom = creator.Utils.CreateRectangle(new RectangleF(0, 0, 500, 500));
        var basePath = creator.AddPath(baseGeom);
        basePath.Fill = creator.CreateSolidColorBrush(Color.LightGray);
        creator.Save(inputPath);

        // Load the existing XPS document
        var document = new XpsDocument(inputPath);

        // Create a transparent rectangle geometry
        var transparentGeom = document.Utils.CreateRectangle(new RectangleF(100, 100, 200, 200));
        var transparentPath = document.AddPath(transparentGeom);
        // Semi‑transparent blue fill (alpha 128)
        transparentPath.Fill = document.CreateSolidColorBrush(Color.FromArgb(128, 0, 0, 255));

        // Save the modified document
        string outputPath = "output.xps";
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
