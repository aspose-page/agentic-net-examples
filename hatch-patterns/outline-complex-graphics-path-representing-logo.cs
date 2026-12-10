// Title: Outline a complex graphics path representing a logo using a Pen built from a predefined Ha
// Description: Outline a complex graphics path representing a logo using a Pen built from a predefined HatchBrush, then save.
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
using System.Drawing;
using System.Drawing.Drawing2D;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string outputPath = "logo_outPS.ps";
        using (Stream outPsStream = new FileStream(outputPath, FileMode.Create))
        {
            PsSaveOptions options = new PsSaveOptions();
            PsDocument document = new PsDocument(outPsStream, options, false);

            // Create a complex graphics path (star + ellipse)
            GraphicsPath path = new GraphicsPath();

            // Star shape
            PointF[] starPoints = new PointF[]
            {
                new PointF(0, 0),
                new PointF(50, 150),
                new PointF(100, 0),
                new PointF(0, 100),
                new PointF(100, 100)
            };
            path.AddPolygon(starPoints);

            // Add an ellipse overlapping the star
            path.AddEllipse(new RectangleF(30, 30, 40, 40));

            // Create a HatchBrush and a Pen based on it
            HatchBrush hatchBrush = new HatchBrush(HatchStyle.DiagonalCross, Color.Blue, Color.Yellow);
            Pen hatchPen = new Pen(hatchBrush, 5);

            // Set the pen as current stroke and outline the path
            document.SetStroke(hatchPen);
            document.Draw(path);

            // Close the page and save the document
            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {Path.GetFullPath("logo_outPS.ps")}");
    }
}
