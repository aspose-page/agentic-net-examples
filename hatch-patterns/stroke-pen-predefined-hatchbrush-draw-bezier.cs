// Title: Set stroke to a Pen using a predefined HatchBrush
// Description: Create a PsDocument, set stroke to a Pen using a predefined HatchBrush, draw a bezier curve, and save.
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
            // Create a 1-page PS document
            PsDocument document = new PsDocument(outPsStream, options, false);

            // Open a page with arbitrary size
            document.OpenPage(600, 800);

            // Create a bezier curve path
            GraphicsPath path = new GraphicsPath();
            // Define control points for the bezier curve
            PointF p0 = new PointF(100, 700);
            PointF p1 = new PointF(200, 500);
            PointF p2 = new PointF(400, 500);
            PointF p3 = new PointF(500, 700);
            path.AddBezier(p0, p1, p2, p3);

            // Create a hatch brush and pen
            HatchBrush hatch = new HatchBrush(HatchStyle.DiagonalCross, Color.Blue, Color.Yellow);
            Pen pen = new Pen(hatch, 2);

            // Set the pen as current stroke and draw the path
            document.SetStroke(pen);
            document.Draw(path);

            // Close the page and save the document
            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {Path.GetFullPath("output.ps")}");
    }
}
