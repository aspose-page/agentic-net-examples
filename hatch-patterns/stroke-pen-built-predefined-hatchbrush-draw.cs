// Title: Set stroke to a Pen built from a predefined HatchBrush
// Description: Create a PsDocument, set stroke to a Pen built from a predefined HatchBrush, draw a polygon, and save.
// Category: Hatch Patterns
// Tags: aspose-page, dotnet, csharp, hatch-patterns
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-hatch-patterns/
// Source: https://docs.aspose.com/page/net/ps/working-with-textures/
// Source: https://docs.aspose.com/page/net/ps/working-with-gradient/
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
        string outputPath = "output.ps";
        using (Stream outPsStream = new FileStream(outputPath, FileMode.Create))
        {
            PsSaveOptions options = new PsSaveOptions();
            PsDocument document = new PsDocument(outPsStream, options, false);

            // Define a polygon
            GraphicsPath path = new GraphicsPath();
            PointF[] points = new PointF[]
            {
                new PointF(100, 100),
                new PointF(200, 50),
                new PointF(300, 100),
                new PointF(250, 200),
                new PointF(150, 200)
            };
            path.AddPolygon(points);

            // Create a hatch brush and pen for stroking
            HatchBrush hatchBrush = new HatchBrush(HatchStyle.DiagonalCross, Color.Blue, Color.Yellow);
            Pen pen = new Pen(hatchBrush, 3);
            document.SetStroke(pen);

            // Draw the polygon outline
            document.Draw(path);

            // Close page and save
            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
