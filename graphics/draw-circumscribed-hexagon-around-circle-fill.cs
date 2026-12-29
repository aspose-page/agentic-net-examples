// Title: Draw a circumscribed hexagon around a circle
// Description: Build XpsDocument, draw a circumscribed hexagon around a circle, fill hexagon with green brush, and save hexagonFilled.xps.
// Category: Graphics
// Tags: aspose-page, dotnet, csharp, graphics, xps, brush
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xps/working-with-visual-brush/
// Source: https://docs.aspose.com/page/net/ps/working-with-textures/
// Source: https://docs.aspose.com/page/net/xps/working-with-gradient/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.Drawing;
using Aspose.Page.XPS;
using Aspose.Page.XPS.XpsModel;

class Program
{
    static void Main()
    {
        // Create a new empty XPS document
        XpsDocument document = new XpsDocument();

        // Get the active page (not used directly here)
        XpsPage page = document.Page;

        // Add a canvas to the page
        XpsCanvas canvas = document.AddCanvas();

        // Define circle parameters
        float radius = 100f;
        PointF center = new PointF(200f, 200f);

        // Create a green solid color brush
        XpsSolidColorBrush greenBrush = document.CreateSolidColorBrush(Color.Green);

        // Create a regular circumscribed hexagon (6 sides) around the circle
        XpsPathGeometry hexagonGeometry = document.Utils.CreateRegularCircumscribedNGon(6, center, radius);

        // Add the hexagon path to the canvas
        XpsPath hexagonPath = canvas.AddPath(hexagonGeometry);

        // Fill the hexagon with the green brush
        hexagonPath.Fill = greenBrush;

        // Save the XPS document
        string outputPath = "hexagonFilled.xps";
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
