// Title: Configure PsSaveOptions with A4 page size
// Description: Configure PsSaveOptions with A4 page size, create a PsDocument, fill text with a predefined HatchBrush, and save.
// Category: Hatch Patterns
// Tags: aspose-page, dotnet, csharp, hatch-patterns, text, page
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-hatch-patterns/
// Source: https://docs.aspose.com/page/net/ps/working-with-text/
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
        string outputPath = "output.ps";

        // Configure save options with A4 page size (595x842 points)
        PsSaveOptions options = new PsSaveOptions();
        options.PageSize = new Aspose.Page.Drawing.Size(595, 842);

        // Create the PostScript document
        using (FileStream outPsStream = new FileStream(outputPath, FileMode.Create))
        {
            PsDocument document = new PsDocument(outPsStream, options, false);

            // Define font and hatch brush
            Font font = new Font("Arial", 72, FontStyle.Bold);
            HatchBrush hatchBrush = new HatchBrush(HatchStyle.DiagonalCross, Color.Red, Color.Yellow);

            // Fill text with the hatch pattern
            document.FillText("ABC", font, 200, 300, hatchBrush);

            // Close the page and save
            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
