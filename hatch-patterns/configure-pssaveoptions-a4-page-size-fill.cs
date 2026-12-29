// Title: Configure PsSaveOptions for A4 page size
// Description: Create a PsDocument, configure PsSaveOptions for A4 page size, fill star shape using a predefined HatchBrush, and save.
// Category: Hatch Patterns
// Tags: aspose-page, dotnet, csharp, hatch-patterns, page, shape
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-hatch-patterns/
// Source: https://docs.aspose.com/page/net/ps/working-with-shapes/
// Source: https://docs.aspose.com/page/net/ps/working-with-textures/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;
using Aspose.Page.Drawing;

class Program
{
    static void Main()
    {
        string outputPath = "star_hatch.ps";
        using (FileStream outPsStream = new FileStream(outputPath, FileMode.Create))
        {
            // Create save options with A4 page size (595x842 points)
            PsSaveOptions options = new PsSaveOptions();
            options.PageSize = new Aspose.Page.Drawing.Size(595, 842);

            // Create a 1‑page PS document
            PsDocument document = new PsDocument(outPsStream, options);

            // Define a star shape using a GraphicsPath
            GraphicsPath starPath = new GraphicsPath();
            PointF[] points = new PointF[]
            {
                new PointF(300, 100),
                new PointF(350, 250),
                new PointF(500, 250),
                new PointF(375, 350),
                new PointF(425, 500),
                new PointF(300, 400),
                new PointF(175, 500),
                new PointF(225, 350),
                new PointF(100, 250),
                new PointF(250, 250)
            };
            starPath.AddPolygon(points);

            // Set a hatch brush as current paint
            HatchBrush hatchBrush = new HatchBrush(HatchStyle.Cross, System.Drawing.Color.Red, System.Drawing.Color.Yellow);
            document.SetPaint(hatchBrush);

            // Fill the star shape
            document.Fill(starPath);

            // Close the page and save the document
            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {Path.GetFullPath("star_hatch.ps")}");
    }
}
