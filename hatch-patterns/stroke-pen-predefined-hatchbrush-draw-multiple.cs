// Title: Set stroke to a Pen using a predefined HatchBrush
// Description: Create a PsDocument, set stroke to a Pen using a predefined HatchBrush, draw multiple lines, and save.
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
        PsSaveOptions options = new PsSaveOptions();

        using (FileStream outPsStream = new FileStream(outputPath, FileMode.Create))
        {
            // Create a 1‑page PostScript document
            PsDocument document = new PsDocument(outPsStream, options, false);

            // Create a hatch brush and a pen that uses it
            HatchBrush hatchBrush = new HatchBrush(HatchStyle.DiagonalCross, Color.Blue, Color.Yellow);
            Pen hatchPen = new Pen(hatchBrush, 2);

            // Set the pen as current stroke
            document.SetStroke(hatchPen);

            // Create a path consisting of several lines
            GraphicsPath path = new GraphicsPath();
            path.StartFigure();
            path.AddLine(50, 50, 250, 50);
            path.AddLine(250, 50, 250, 150);
            path.AddLine(250, 150, 50, 150);
            path.AddLine(50, 150, 50, 50);
            path.CloseFigure();

            // Draw the path with the hatch‑pattern pen
            document.Draw(path);

            // Close the page and save the document
            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
