// Title: Fill text with a HatchBrush
// Description: Create a PsDocument, fill text with a HatchBrush, outline it using a Pen with same HatchBrush, then save.
// Category: Hatch Patterns
// Tags: aspose-page, dotnet, csharp, hatch-patterns, text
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
        using (Stream outPsStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
        {
            PsSaveOptions options = new PsSaveOptions();
            PsDocument document = new PsDocument(outPsStream, options, false);

            // Open a page with desired size
            document.OpenPage(600, 800);

            // Create hatch brush and corresponding pen
            HatchBrush hatchBrush = new HatchBrush(HatchStyle.DiagonalCross, Color.Red, Color.Yellow);
            Pen hatchPen = new Pen(hatchBrush, 5);
            Font font = new Font("Arial", 96, FontStyle.Bold);

            // Fill and outline the text using the same hatch pattern
            document.FillAndStrokeText("Hello", font, 100, 200, hatchBrush, hatchPen);

            // Close the page and save the document
            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
