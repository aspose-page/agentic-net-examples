// Title: Instantiate a PsDocument
// Description: Instantiate a PsDocument, draw a star graphics path using a Pen built from a predefined HatchBrush, then save.
// Category: Hatch Patterns
// Tags: aspose-page, dotnet, csharp, hatch-patterns
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-hatch-patterns/
// Source: https://docs.aspose.com/page/net/ps/working-with-textures/
// Source: https://docs.aspose.com/page/net/ps/working-with-clips/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string outputPath = "star_hatch.ps";

        using (Stream outStream = new FileStream(outputPath, FileMode.Create))
        {
            PsSaveOptions options = new PsSaveOptions();
            PsDocument document = new PsDocument(outStream, options, false);

            // Create a star shape using a graphics path
            GraphicsPath starPath = new GraphicsPath();
            PointF[] points = new PointF[]
            {
                new PointF(0, -50),
                new PointF(14, -20),
                new PointF(47, -15),
                new PointF(23, 7),
                new PointF(29, 40),
                new PointF(0, 25),
                new PointF(-29, 40),
                new PointF(-23, 7),
                new PointF(-47, -15),
                new PointF(-14, -20)
            };
            starPath.AddPolygon(points);

            // Position the star on the page
            document.Translate(200, 200);

            // Create a hatch brush and a pen using that brush
            HatchBrush hatchBrush = new HatchBrush(HatchStyle.Wave, Color.Blue, Color.Yellow);
            Pen hatchPen = new Pen(hatchBrush, 3);

            // Set the pen as current stroke and draw the star
            document.SetStroke(hatchPen);
            document.Draw(starPath);

            // Finish the page and save the document
            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
