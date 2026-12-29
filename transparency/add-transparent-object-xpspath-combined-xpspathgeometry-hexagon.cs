// Title: Add a transparent object using XpsPath combined with XpsPathGeometry of a hexagon
// Description: Load an XPS document, add a transparent object using XpsPath combined with XpsPathGeometry of a hexagon, then save.
// Category: Transparency
// Tags: aspose-page, dotnet, csharp, transparency, xps
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xps/working-with-transparency/
// Source: https://docs.aspose.com/page/net/xps/working-with-gradient/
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
        // Load existing XPS document
        var document = new XpsDocument("data/sample.xps");

        // Create a regular inscribed hexagon geometry
        PointF center = new PointF(200f, 200f);
        float radius = 80f;
        XpsPathGeometry hexagon = document.Utils.CreateRegularInscribedNGon(6, center, radius);

        // Add a canvas to the active page and create a path with the hexagon geometry
        XpsCanvas canvas = document.AddCanvas();
        XpsPath path = canvas.AddPath(hexagon);

        // Create a semi‑transparent blue brush and assign it as the fill
        var transparentBlue = document.CreateSolidColorBrush(Color.FromArgb(128, Color.Blue));
        path.Fill = transparentBlue;

        // Save the modified XPS document
        string outputPath = "output.xps";
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
