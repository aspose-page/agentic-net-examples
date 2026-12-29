// Title: Instantiate a PsDocument
// Description: Instantiate a PsDocument, set stroke to a Pen built from a predefined HatchBrush, draw a polyline, and save.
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

        using (FileStream outStream = new FileStream(outputPath, FileMode.Create))
        {
            PsSaveOptions options = new PsSaveOptions();
            PsDocument document = new PsDocument(outStream, options, false);

            // Create a polyline path
            GraphicsPath path = new GraphicsPath();
            PointF[] points = new PointF[]
            {
                new PointF(100, 100),
                new PointF(200, 150),
                new PointF(250, 250),
                new PointF(150, 300),
                new PointF(100, 100) // close the polyline
            };
            path.AddLines(points);

            // Create a hatch brush and pen for stroking
            HatchBrush hatchBrush = new HatchBrush(HatchStyle.DiagonalCross, Color.Blue, Color.Yellow);
            Pen pen = new Pen(hatchBrush, 2f);

            // Set the pen as current stroke and draw the polyline
            document.SetStroke(pen);
            document.Draw(path);

            // Close the page and save the document
            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {Path.GetFullPath(outputPath)}");
    }
}
