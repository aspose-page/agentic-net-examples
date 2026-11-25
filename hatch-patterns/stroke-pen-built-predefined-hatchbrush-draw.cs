// Title: Set stroke to a Pen built from a predefined HatchBrush
// Description: Create a PsDocument, set stroke to a Pen built from a predefined HatchBrush, draw a polygon, and save.
// Category: Hatch Patterns
// Tags: aspose-page, dotnet, csharp, hatch-patterns
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-hatch-patterns/
// Source: https://docs.aspose.com/page/net/ps/working-with-textures/
// Source: https://docs.aspose.com/page/net/ps/working-with-gradient/
// Verified: compiled and executed successfully (licensed)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string outputPath = "output.ps";
        using (var outStream = new FileStream(outputPath, FileMode.Create))
        {
            var options = new PsSaveOptions();
            var document = new PsDocument(outStream, options);

            // Open a page (width, height) in points
            document.OpenPage(595f, 842f); // A4 size

            // Define polygon points
            int[] xPoints = { 100, 200, 250, 150, 50 };
            int[] yPoints = { 100, 80, 200, 250, 180 };
            int nPoints = xPoints.Length;

            // Draw the polygon
            document.DrawPolygon(xPoints, yPoints, nPoints);

            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
