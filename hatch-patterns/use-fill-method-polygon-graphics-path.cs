// Title: Use the Fill method with a polygon graphics path
// Description: Create a PsDocument, use the Fill method with a polygon graphics path and a predefined HatchBrush, then save.
// Category: Hatch Patterns
// Tags: aspose-page, dotnet, csharp, hatch-patterns
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-hatch-patterns/
// Source: https://docs.aspose.com/page/net/ps/working-with-textures/
// Source: https://docs.aspose.com/page/net/ps/working-with-gradient/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string outputPath = "output.ps";

        // Create save options (default A4 size)
        PsSaveOptions options = new PsSaveOptions();

        // Create output stream for the PS document
        using (FileStream outPsStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
        {
            // Create a 1‑page PS document
            PsDocument document = new PsDocument(outPsStream, options, false);

            // Open a page with arbitrary size
            document.OpenPage(500, 500);

            // Define a polygon (triangle) path
            GraphicsPath polygon = new GraphicsPath();
            PointF[] points = new PointF[]
            {
                new PointF(100, 100),
                new PointF(400, 100),
                new PointF(250, 400)
            };
            polygon.AddPolygon(points);

            // Set a hatch brush as current paint
            HatchBrush hatchBrush = new HatchBrush(HatchStyle.DiagonalCross, Color.Red, Color.Yellow);
            document.SetPaint(hatchBrush);

            // Fill the polygon with the hatch pattern
            document.Fill(polygon);

            // Close the page
            document.ClosePage();

            // Save the document (already written to the stream)
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
