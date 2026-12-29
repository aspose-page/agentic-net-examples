// Title: Fill polygon with predefined HatchBrush
// Description: Create a PsDocument, fill polygon with predefined HatchBrush, then apply PsSaveOptions with A4 page size and save.
// Category: Hatch Patterns
// Tags: aspose-page, dotnet, csharp, hatch-patterns, page
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-hatch-patterns/
// Source: https://docs.aspose.com/page/net/ps/working-with-shapes/
// Source: https://docs.aspose.com/page/net/ps/working-with-textures/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;
using Aspose.Page.Drawing;

class Program
{
    static void Main()
    {
        string outputPath = "output.ps";

        // Create save options with A4 page size (595x842 points)
        PsSaveOptions options = new PsSaveOptions();
        options.PageSize = new Aspose.Page.Drawing.Size(595, 842);

        // Create the PS document writing to a file stream
        using (FileStream outStream = new FileStream(outputPath, FileMode.Create))
        {
            // false = not multipaged (single page)
            PsDocument document = new PsDocument(outStream, options, false);

            // Define a polygon (triangle) path
            GraphicsPath path = new GraphicsPath();
            PointF[] points = new PointF[]
            {
                new PointF(100f, 100f),
                new PointF(300f, 100f),
                new PointF(200f, 300f)
            };
            path.AddPolygon(points);

            // Set a hatch brush as the current paint
            HatchBrush hatchBrush = new HatchBrush(HatchStyle.DiagonalCross, System.Drawing.Color.Blue, System.Drawing.Color.LightGray);
            document.SetPaint(hatchBrush);

            // Fill the polygon with the hatch pattern
            document.Fill(path);

            // Close the page and save the document
            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
