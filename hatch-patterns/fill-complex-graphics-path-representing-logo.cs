// Title: Fill a complex graphics path representing a logo using a predefined HatchBrush in a PsDocu
// Description: Fill a complex graphics path representing a logo using a predefined HatchBrush in a PsDocument, then save.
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
        string outputPath = "logo.ps";

        // Create save options (default A4)
        PsSaveOptions options = new PsSaveOptions();

        // Create output stream for the PostScript document
        using (FileStream outPsStream = new FileStream(outputPath, FileMode.Create))
        {
            // Create a 1‑page PS document
            PsDocument document = new PsDocument(outPsStream, options, false);

            // Save current graphics state
            document.WriteGraphicsSave();

            // Translate to a convenient origin
            document.Translate(100, 100);

            // Create a complex path (a simple star logo)
            GraphicsPath logoPath = new GraphicsPath();
            PointF[] points = new PointF[]
            {
                new PointF(0, -50),
                new PointF(14, -20),
                new PointF(47, -15),
                new PointF(23, 10),
                new PointF(29, 40),
                new PointF(0, 25),
                new PointF(-29, 40),
                new PointF(-23, 10),
                new PointF(-47, -15),
                new PointF(-14, -20)
            };
            logoPath.AddPolygon(points);

            // Create a predefined hatch brush
            HatchBrush hatchBrush = new HatchBrush(HatchStyle.DiagonalCross, Color.Blue, Color.Yellow);

            // Set the hatch brush as current paint
            document.SetPaint(hatchBrush);

            // Fill the logo path with the hatch pattern
            document.Fill(logoPath);

            // Create a pen using the same hatch brush for outlining
            Pen outlinePen = new Pen(hatchBrush, 2);
            document.SetStroke(outlinePen);
            document.Draw(logoPath);

            // Restore graphics state
            document.WriteGraphicsRestore();

            // Close the page and save the document
            document.ClosePage();
            document.Save();

            // Ensure data is flushed
            outPsStream.Flush();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
