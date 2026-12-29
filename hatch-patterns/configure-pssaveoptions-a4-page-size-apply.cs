// Title: Configure PsSaveOptions with A4 page size
// Description: Configure PsSaveOptions with A4 page size, apply it when saving a PsDocument containing hatch‑filled text, and output file.
// Category: Hatch Patterns
// Tags: aspose-page, dotnet, csharp, hatch-patterns, text, page
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-hatch-patterns/
// Source: https://docs.aspose.com/page/net/ps/working-with-text/
// Source: https://docs.aspose.com/page/net/ps/working-with-pages/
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
        string outputPath = "hatch_filled_text.ps";

        // Configure save options with A4 page size (595x842 points)
        PsSaveOptions options = new PsSaveOptions();
        options.PageSize = new Aspose.Page.Drawing.Size(595, 842);

        // Create output stream for the PostScript document
        using (FileStream outPsStream = new FileStream(outputPath, FileMode.Create))
        {
            // Create a single‑page PS document with the options
            PsDocument document = new PsDocument(outPsStream, options, false);

            // Prepare hatch brush and pen for filling and stroking
            HatchBrush fillBrush = new HatchBrush(HatchStyle.DiagonalCross, System.Drawing.Color.Red, System.Drawing.Color.Yellow);
            Pen strokePen = new Pen(System.Drawing.Color.Black, 2);

            // Define a font for the text
            Font font = new Font("Arial", 96, FontStyle.Bold);

            // Fill and stroke the text with the hatch pattern
            document.FillAndStrokeText("ABC", font, 200, 300, fillBrush, strokePen);

            // Close the page and save the document
            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
