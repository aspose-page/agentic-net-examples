// Title: Set stroke in a PsDocument to a Pen built from a predefined HatchBrush
// Description: Set stroke in a PsDocument to a Pen built from a predefined HatchBrush, outline an ellipse, and save.
// Category: Hatch Patterns
// Tags: aspose-page, dotnet, csharp, hatch-patterns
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

class Program
{
    static void Main()
    {
        string outputPath = "AddEllipseWithHatch_outPS.ps";

        // Create save options (default A4)
        PsSaveOptions options = new PsSaveOptions();

        // Create output stream for the PostScript document
        using (Stream outPsStream = new FileStream(outputPath, FileMode.Create))
        {
            // Create a 1-page PS document
            PsDocument document = new PsDocument(outPsStream, options, false);

            // Create an ellipse graphics path
            GraphicsPath ellipsePath = new GraphicsPath();
            ellipsePath.AddEllipse(new RectangleF(200, 150, 200, 100));

            // Create a hatch brush and pen for stroking
            HatchBrush hatchBrush = new HatchBrush(HatchStyle.DiagonalCross, Color.Blue, Color.Yellow);
            Pen hatchPen = new Pen(hatchBrush, 4);

            // Set the pen as current stroke
            document.SetStroke(hatchPen);

            // Outline the ellipse
            document.Draw(ellipsePath);

            // Close the page and save the document
            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
