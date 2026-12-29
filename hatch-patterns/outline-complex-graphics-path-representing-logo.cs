// Title: Outline a complex graphics path representing a logo using a Pen built from a predefined Ha
// Description: Outline a complex graphics path representing a logo using a Pen built from a predefined HatchBrush, then save.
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
        string outputPath = "logo_hatch.ps";

        using (Stream outPsStream = new FileStream(outputPath, FileMode.Create))
        {
            PsSaveOptions options = new PsSaveOptions();
            PsDocument document = new PsDocument(outPsStream, options, false);

            // Create a star-shaped path (logo)
            GraphicsPath path = new GraphicsPath();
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
            // Translate to a visible position
            Matrix translate = new Matrix();
            translate.Translate(200, 200);
            translate.TransformPoints(points);
            path.AddPolygon(points);

            // Create a predefined hatch brush and pen
            HatchBrush hatchBrush = new HatchBrush(HatchStyle.DiagonalCross, Color.Red, Color.Yellow);
            Pen hatchPen = new Pen(hatchBrush, 4);

            // Set the pen as current stroke and draw the outline
            document.SetStroke(hatchPen);
            document.Draw(path);

            // Finish page and save
            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {Path.GetFullPath("logo_hatch.ps")}");
    }
}
